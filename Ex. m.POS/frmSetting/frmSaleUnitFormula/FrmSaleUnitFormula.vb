Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSaleUnitFormula
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmSaleUnitFormulaADD.txtSaleUName.Enabled = True
        FrmSaleUnitFormulaADD.ShowDialog()
    End Sub
    Public Sub LoadDgv()
        Try
            'pUName,sUName
            'Dim Sq As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,pUName,sUName,u1Name,u2Name,u3Name,u4Name,u1Qty,u2Qty,u3Qty,u4Qty,rKey,AID From TblSaleUnit Where rKey = '" & RegKey & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Stock/LoadDgv_Sale_UnitFormula/" & RegKey)
            With DgvEdit
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 12
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "pUName"
                    .Columns(2).DataPropertyName = "sUName"
                    .Columns(3).DataPropertyName = "u1Name"
                    .Columns(4).DataPropertyName = "u1Qty"
                    .Columns(5).DataPropertyName = "u2Name"
                    .Columns(6).DataPropertyName = "u2Qty"
                    .Columns(7).DataPropertyName = "u3Name"
                    .Columns(8).DataPropertyName = "u3Qty"
                    .Columns(9).DataPropertyName = "u4Name"
                    .Columns(10).DataPropertyName = "u4Qty"
                    .Columns(11).DataPropertyName = "AID"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    Dim dtCopy As DataTable = dt.Copy()
                    If dtCopy.Columns.Contains("Row") Then
                        dtCopy.Columns.Remove("Row")
                    End If

                    If SrvCloud = "c" Then FillCopy_SqLite_FromDtTable("TblSaleUnit", dtCopy)
                    'ReLoad_SaleUnit()
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try

    End Sub
    Private Sub EditSName_()
        Try
            MenuStrip1.Hide()
            With FrmEditSaleUnitName
                .txtSaleUName.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                .txtOName.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                .AID.Text = DgvEdit.CurrentRow.Cells(11).Value.ToString
                .ShowDialog()
            End With

        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        Try
            MenuStrip1.Hide()
            With FrmSaleUnitFormulaADD
                .cboPUnit.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                .txtSaleUName.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                .cbo1Unit.Text = DgvEdit.CurrentRow.Cells(3).Value.ToString
                .cbo2Unit.Text = DgvEdit.CurrentRow.Cells(5).Value.ToString
                .cbo3Unit.Text = DgvEdit.CurrentRow.Cells(7).Value.ToString
                .cbo4Unit.Text = DgvEdit.CurrentRow.Cells(9).Value.ToString
                .txt1Unit.Text = DgvEdit.CurrentRow.Cells(4).Value.ToString
                .txt2Unit.Text = DgvEdit.CurrentRow.Cells(6).Value.ToString
                .txt3Unit.Text = DgvEdit.CurrentRow.Cells(8).Value.ToString
                .txt4Unit.Text = DgvEdit.CurrentRow.Cells(10).Value.ToString
                .AID.Text = DgvEdit.CurrentRow.Cells(11).Value.ToString
                If .cboPUnit.Text <> "" Then
                    .lblPU1.Text = "၁ " & .cboPUnit.Text
                Else
                    .lblPU1.Text = ""
                End If
                If .cbo1Unit.Text <> "" Then
                    .lblPU2.Text = "၁ " & .cbo1Unit.Text
                Else
                    .lblPU2.Text = ""
                End If
                If .cbo2Unit.Text <> "" Then
                    .lblPU3.Text = "၁ " & .cbo2Unit.Text
                Else
                    .lblPU3.Text = ""
                End If
                If .cbo3Unit.Text <> "" Then
                    .lblPU4.Text = "၁ " & .cbo3Unit.Text
                Else
                    .lblPU4.Text = ""
                End If
                .txtSaleUName.Enabled = False
                .ShowDialog()
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Dele()
        Try
            MenuStrip1.Hide()
            If DgvEdit.CurrentRow.Cells(11).Value.ToString <> "'" Then
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    Dim AID_SqLite As Integer = 0
                    Dim jsonObjectnew As New JObject()
                    Dim SName_ As String = DgvEdit.CurrentRow.Cells(2).Value.ToString
                    jsonObjectnew("Name_") = SName_
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("AID_") = DgvEdit.CurrentRow.Cells(11).Value.ToString
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/Dele_SaleUnitFormula", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            AID_SqLite = GetString_to_ID_off("Select AID From TblStock Where sUName = '" & SName_ & "' LIMIT 1")
                            If AID_SqLite > 0 Then CreateTBL_Off("Delete From TblSaleUnit where AID = '" & AID_SqLite & "'")
                            DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If

                    'Dim AID_SqLite As Integer = 0
                    'Dim SName_ As String = DgvEdit.CurrentRow.Cells(2).Value.ToString
                    'Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where sUName = N'" & SName_ & "' and rKey = '" & RegKey & "'")
                    'If Chk_AID > 0 Then
                    '    MsgBox("Already Used, Can't Delete!")
                    '    Exit Sub
                    'Else
                    '    AID_SqLite = GetString_to_ID_off("Select AID From TblStock Where sUName = '" & SName_ & "' LIMIT 1")
                    'End If
                    'If CreateTBL("Delete From TblSaleUnit where AID = '" & DgvEdit.CurrentRow.Cells(11).Value.ToString & "'") = True Then
                    '    If AID_SqLite > 0 Then CreateTBL_Off("Delete From TblSaleUnit where AID = '" & AID_SqLite & "'")
                    '    DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                    '    MsgBox("Delete Complete!")
                    'Else
                    '    MsgBox("Delete Fails!")
                    'End If
                End If
            End If
        Catch ex As Exception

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
            If DgvEdit.Rows.Count > 1 Then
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
    Public Sub LoadUnit()
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select UName From TblUnit where rKey = '" & RegKey & "'", conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select UName From TblUnit", con_off)
            da.Fill(ds, "A")
        End If

        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmSaleUnitFormulaADD.cboPUnit.DataSource = ds.Tables("A")
        FrmSaleUnitFormulaADD.cboPUnit.DisplayMember = "UName"
    End Sub
    Private Sub FrmSaleUnitFormula_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvEdit)
        MenuStrip1.Items.Clear()
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Add("Formula ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("အရောင်း Unit အမည် ပြင်ရန်", Nothing, New EventHandler(AddressOf EditSName_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        DgvEdit.DefaultCellStyle.Font = Ft9b
        DgvEdit.ColumnHeadersDefaultCellStyle.Font = Ft11

        LoadDgv()

        LoadUnit()
        If SrvCloud = "f" Then
            Dim sq As String = "Select DISTINCT u1Name From TblSaleUnit where rKey = '" & RegKey & "'"
            LoadComboxAID(FrmSaleUnitFormulaADD.cbo1Unit, sq)
            LoadComboxAID(FrmSaleUnitFormulaADD.cbo2Unit, "Select DISTINCT u2Name From TblSaleUnit where rKey = '" & RegKey & "'")
            LoadComboxAID(FrmSaleUnitFormulaADD.cbo3Unit, "Select DISTINCT u3Name From TblSaleUnit where rKey = '" & RegKey & "'")
            LoadComboxAID(FrmSaleUnitFormulaADD.cbo4Unit, "Select DISTINCT u4Name From TblSaleUnit where rKey = '" & RegKey & "'")
        Else
            Dim sq As String = "Select DISTINCT u1Name From TblSaleUnit"
            LoadComboxAID_off(FrmSaleUnitFormulaADD.cbo1Unit, sq)
            LoadComboxAID_off(FrmSaleUnitFormulaADD.cbo2Unit, "Select DISTINCT u2Name From TblSaleUnit")
            LoadComboxAID_off(FrmSaleUnitFormulaADD.cbo3Unit, "Select DISTINCT u3Name From TblSaleUnit")
            LoadComboxAID_off(FrmSaleUnitFormulaADD.cbo4Unit, "Select DISTINCT u4Name From TblSaleUnit")
        End If
    End Sub

    Private Sub FrmSaleUnitFormula_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If SrvCloud = "c" Then Get_CloudTblSaleUnit() 'ReLoad_SaleUnit()
    End Sub
End Class