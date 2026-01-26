'TblServices TOP (200) AID, SName, Price, UName, rKey, Catg_1, Catg_2, Catg_3, C1Price, C2Price, C3Price
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class frmServices2
    Private Sub frmServices_Load(sender As Object, e As EventArgs) Handles Me.Load
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
        loadDGV()
        LoadUnit()
        LoadCatg()
        DesignDGV(DgvEdit)

        If x_VrInPoint = True Then
            DgvEdit.Columns(3).DefaultCellStyle.Format = "N2"
            DgvEdit.Columns(5).DefaultCellStyle.Format = "N2"
            DgvEdit.Columns(7).DefaultCellStyle.Format = "N2"
            DgvEdit.Columns(9).DefaultCellStyle.Format = "N2"
        Else
            DgvEdit.Columns(3).DefaultCellStyle.Format = "N0"
            DgvEdit.Columns(5).DefaultCellStyle.Format = "N0"
            DgvEdit.Columns(7).DefaultCellStyle.Format = "N0"
            DgvEdit.Columns(9).DefaultCellStyle.Format = "N0"
        End If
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
        FrmServicesAdd2.cboUnit.DataSource = ds.Tables("A")
        FrmServicesAdd2.cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub LoadCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Catg_1 From TblServices", con_off) 'Group By Catg
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Catg_1") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmServicesAdd2.cboCatg1.DataSource = ds.Tables("A")
        FrmServicesAdd2.cboCatg1.DisplayMember = "Catg_1"
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmServicesAdd2.AID.Text = ""
        FrmServicesAdd2.ShowDialog()
    End Sub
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

    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            With FrmServicesAdd2
                .txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                .txtName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                .cboUnit.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                .txtPrice.Text = DgvEdit.CurrentRow.Cells(3).Value
                .cboCatg1.Text = DgvEdit.CurrentRow.Cells(4).Value
                .cboCatg2.Text = DgvEdit.CurrentRow.Cells(5).Value
                .cboCatg3.Text = DgvEdit.CurrentRow.Cells(6).Value
                .txtPriceC1.Text = DgvEdit.CurrentRow.Cells(7).Value
                .txtPriceC2.Text = DgvEdit.CurrentRow.Cells(8).Value
                .txtPriceC3.Text = DgvEdit.CurrentRow.Cells(9).Value
                .AID.Text = DgvEdit.CurrentRow.Cells(10).Value
                .ShowDialog()
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim StSDrt As String = ""
                Dim AID_ As Integer = DgvEdit.CurrentRow.Cells(10).Value
                Dim Name_ As String = DgvEdit.CurrentRow.Cells(1).Value.ToString
                If AID_ > 0 Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("AID") = AID_.ToString
                    jsonObjectnew("Name_") = Name_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("RegAcNo") = RegAcNo
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Dele_Service", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            SendNoti("Services", "")
                            DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Public Sub loadDGV()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/loadDGV_Service2/" & DbName & "/" & RegKey)
            With DgvEdit
                .DataSource = Nothing
                'Catg_1, Catg_2, Catg_3, C1Price, C2Price, C3Price
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "UName"
                    .Columns(3).DataPropertyName = "Price"
                    .Columns(4).DataPropertyName = "Catg_1"
                    .Columns(5).DataPropertyName = "C1Price"
                    .Columns(6).DataPropertyName = "Catg_2"
                    .Columns(7).DataPropertyName = "C2Price"
                    .Columns(8).DataPropertyName = "Catg_3"
                    .Columns(9).DataPropertyName = "C3Price"
                    .Columns(10).DataPropertyName = "AID"
                    .Columns(10).Visible = False
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
            MsgBox(ex.Message)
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

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub
End Class
