Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class FrmSpEdit
    Public DoAction As String
    Public Sub ReportSellByDate(ByVal v1 As String, ByVal FindType As String)
        Try
            '=========
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'gName,AID,rKey
            'TblServices  AID, SName, Price, UName, rKey
            da = New SqlDataAdapter(v1, conn)
            da.Fill(ds, "E")
            With DgvEdit
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "gName"

                    .Columns(1).HeaderText = "အမည်"
                    .Columns(1).Width = 250

                    If (FindType = "Store" Or FindType = "Catg" Or FindType = "Unit") Then
                        .Columns(2).DataPropertyName = "AID"
                        .Columns(3).DataPropertyName = "rKey"

                        .Columns(2).Visible = False
                        .Columns(3).Visible = False
                    End If

                    If (FindType = "Service") Then
                        .Columns(2).Visible = True
                        .Columns(3).Visible = True

                        .Columns(1).HeaderText = "အမည်"
                        .Columns(1).Width = 250

                        .Columns(2).DataPropertyName = "UName"
                        .Columns(2).HeaderText = "Unit"
                        .Columns(2).Width = 100

                        .Columns(3).DataPropertyName = "Price"
                        .Columns(3).HeaderText = "Price"
                        .Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
                        .Columns(3).DefaultCellStyle.Format = "N2"
                        .Columns(3).Width = 100

                        .Columns(4).DataPropertyName = "AID"
                        .Columns(5).DataPropertyName = "rKey"
                    End If
                    .Columns(4).Visible = False
                    .Columns(5).Visible = False

                    .DataSource = ds.Tables("E")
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
            'Dim Qty As Double = ChangeNumber(DataGridView1.CurrentRow.Cells(12).Value.ToString)
            'If Qty <= 0 Then
            '    MsgBox("Invalid Edit!")
            'End If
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
    Private Sub LoadUnit()
        'Select Catg,UName From TblStock  group by Catg,UName
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select UName From TblStock Group By UName", con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("UName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        FrmServicesAdd.cboUnit.DataSource = ds.Tables("A")
        FrmServicesAdd.cboUnit.DisplayMember = "UName"
    End Sub
    Private Sub UCEditDelete_Load(sender As Object, e As EventArgs) Handles Me.Load
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        DgvEdit.DefaultCellStyle.Font = Ft9b
        DgvEdit.ColumnHeadersDefaultCellStyle.Font = Ft9b

        'FrmServicesAdd.cboUnit.Items.Clear()
        'Dim UnitKey = Lite_Stock_Table.AsEnumerable().GroupBy(Function(row) row.Field(Of String)("UName"))
        'For Each Ugp In UnitKey
        '    FrmServicesAdd.cboUnit.Items.Add(Ugp.Key)
        'Next
        LoadUnit()

        Button1.Visible = False
        Dim Rnt As String = ""
        Select Case DoAction
            Case "Store"
                Button1.Visible = True
                Button1.Text = "ဆိုင်/ဂိုထောင်ထည့်ရန်"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Store As gName,AID,rKey From TblStore Where rKey = '" & RegKey & "'"
            Case "Counter"
                Button1.Visible = True
                Button1.Text = "ကောင်တာထည့်ရန်"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Counter As gName,AID,rKey From TblCounter Where rKey = '" & RegKey & "'"
            Case "Catg"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,Catg As gName,AID,rKey From TblCatg Where rKey = '" & RegKey & "'"
            Case "Unit"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,UName As gName,AID,rKey From TblUnit Where rKey = '" & RegKey & "'"
            Case "Service"
                Rnt = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,SName As gName,Price,UName,AID,rKey From TblServices Where rKey = '" & RegKey & "'"
        End Select
        ReportSellByDate(Rnt, DoAction)
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
        Try
            Dim GTbl As String = GetDbTbl()
            If GTbl = "TblServices" Then
                With FrmServicesAdd
                    .txtName.Text = DgvEdit.CurrentRow.Cells(1).Value.ToString
                    .cboUnit.Text = DgvEdit.CurrentRow.Cells(2).Value.ToString
                    .txtPrice.Text = DgvEdit.CurrentRow.Cells(3).Value
                    .AID.Text = DgvEdit.CurrentRow.Cells(4).Value
                    .ShowDialog()
                End With
            Else
                With FrmAddOther
                    .Text = GetName()
                    .txtName.Text = DgvEdit.CurrentRow.Cells(1).Value
                    .AID.Text = DgvEdit.CurrentRow.Cells(2).Value
                    .ShowDialog()
                End With
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Function GetName() As String
        Dim Rtn As String = ""
        Select Case DoAction
            Case "Store"
                Rtn = "ဆိုင်/ဂိုထောင်"
            Case "Catg"
                Rtn = "ကုန်ပစ္စည်း အမျိုးအစာ"
            Case "Unit" 'Unit
                Rtn = "Unit"
            Case "Service"
                Rtn = "ဝန်ဆောင်မှု"
            Case "Counter"
                Rtn = "ကောင်တာ"
        End Select
        Return Rtn
    End Function
    Private Function GetDbTbl() As String
        Dim Rtn As String = ""
        Select Case DoAction
            Case "Store"
                Rtn = "TblStore"
            Case "Catg"
                Rtn = "TblCatg"
            Case "Unit" 'Unit
                Rtn = "TblUnit"
            Case "Service"
                Rtn = "TblServices"
            Case "Counter"
                Rtn = "TblCounter"
        End Select
        Return Rtn
    End Function
    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim GTbl As String = GetDbTbl()
                If GTbl = "" Then
                    MsgBox("Invalid Delete!")
                End If
                Dim AID_ As Integer = 0
                'Dim rKey As String = ""
                Dim Name_ As String = DgvEdit.CurrentRow.Cells(1).Value.ToString
                If GTbl = "TblServices" Then
                    AID_ = DgvEdit.CurrentRow.Cells(4).Value
                    'rKey = DataGridView1.CurrentRow.Cells(5).Value.ToString
                Else
                    AID_ = DgvEdit.CurrentRow.Cells(2).Value
                    'rKey = DataGridView1.CurrentRow.Cells(3).Value.ToString
                End If
                If AID_ > 0 Then
                    If GTbl = "TblStore" Then
                        Dim Chk_AID As Integer = GetString_to_ID("Select Top(1) AID From TblStock Where Store = N'" & Name_ & "'")
                        If Chk_AID > 0 Then
                            MsgBox("Already Used, Can't Delete!")
                            Exit Sub
                        End If
                    End If
                    If CreateTBL("Delete From " & GTbl & " where AID = '" & AID_ & "'") = True Then
                        DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                        MsgBox("Delete Complete!")
                    End If

                Else
                    MsgBox("Invalid Delete!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmAddOther
            .Text = GetName()
            .AID.Text = ""
            .ShowDialog()
        End With
    End Sub
End Class