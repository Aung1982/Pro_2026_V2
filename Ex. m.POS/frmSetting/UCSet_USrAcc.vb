Imports System.Data.SqlClient
Public Class UCSet_USrAcc
    Public Shared U As UCSet_USrAcc
    Public Shared Dgv_Sale As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        lblReg.Text = RegKey
        lblRegPh1.Text = RegPhNo
        lblRegPh2.Text = RegPhNo2
        lblSrvAdd.Text = SrvAddress
        lblDBName.Text = DbName
        ReportSellByDate()

    End Sub
    Public Sub ReportSellByDate()
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            '    Dim SupName As String = "ISNULL((Select Top(1) D1.CName from TblCProfile As D1 where D1.AID = S.CAID and rKey = '" & RegKey & "'),'') As CName,"
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd,rKey from TblAccount As S Where rKey = '" & RegKey & "' Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DgvCust
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 6
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "UserName"
                    .Columns(2).DataPropertyName = "Pwd"
                    .Columns(3).DataPropertyName = "ExpDate"
                    .Columns(4).DataPropertyName = "LogInStd"
                    .Columns(5).DataPropertyName = "AID"
                    .DataSource = ds.Tables("E")

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub UCSet_USrAcc_Load(sender As Object, e As EventArgs) Handles Me.Load
        MenuStrip1.Items.Clear()
        'MenuStrip1.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
        'MenuStrip1.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()
    End Sub
    'Private Sub Edit_()
    '    MenuStrip1.Hide()
    '    Try
    '        With FrmInEditAmt
    '            .txtCash.Text = DgvCust.CurrentRow.Cells(3).Value
    '            Dim DAmt As Double = DgvCust.CurrentRow.Cells(4).Value
    '            If DAmt <> 0 Then
    '                .txtDisc.Enabled = True
    '            Else
    '                .txtDisc.Enabled = False
    '            End If
    '            .txtDate.Text = DgvCust.CurrentRow.Cells(1).Value
    '        End With
    '    Catch ex As Exception

    '    End Try

    'End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DgvCust.MouseClick
        Try

            If DgvCust.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DgvCust.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DgvCust.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DgvCust.HitTest(e.X, e.Y)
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
End Class
