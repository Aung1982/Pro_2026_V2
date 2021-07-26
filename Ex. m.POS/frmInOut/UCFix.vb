Imports System.Data.SqlClient
Public Class UCFix
    Public Shared U As UCFix
    Public Shared Dgv_Fix As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        cboStation.DataSource = Store_Table
        cboStation.DisplayMember = "Store"

        lblTotal.Text = "0"

        txtClrs()
    End Sub
    Private Sub UCFix_Load(sender As Object, e As EventArgs) Handles Me.Load
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DEPRECIATION ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelInAmt))
        MenuStrip1.Hide()

        Dgv_Fix = Me.DgvFix

        Dgv_Fix.DefaultCellStyle.Font = Ft9b
        Dgv_Fix.ColumnHeadersDefaultCellStyle.Font = Ft9b

        AddHandler Dgv_Fix.MouseClick, AddressOf DataGridView1_MouseClick
    End Sub
    Public Sub ReportSellByDate(ByVal v1 As String)
        Try
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'Dim SupName As String = "ISNULL((Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SAID and rKey = '" & RegKey & "'),'') As CName,"
            'TbFixedAccess AID,IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey from TbFixedAccess As S " & v1 & " Order By AID"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With Dgv_Fix
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Store"
                    .Columns(3).DataPropertyName = "Title"
                    .Columns(4).DataPropertyName = "PrdMonth"
                    .Columns(5).DataPropertyName = "LstDate"
                    .Columns(6).DataPropertyName = "Amount"
                    .Columns(7).DataPropertyName = "Remark"
                    .Columns(8).DataPropertyName = "AID"
                    Dim R As DataRow = ds.Tables("E").NewRow
                    Dim r1 As Double = ds.Tables("E").Compute("SUM(Amount)", "")
                    R("Title") = "Total"
                    R("Amount") = r1
                    ds.Tables("E").Rows.Add(R)
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                    lblTotal.Text = CStr(r1)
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
    Private Sub DataGridView1_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles Dgv_Fix.MouseClick
        Try
            If Dgv_Fix.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = Dgv_Fix.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = Dgv_Fix.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = Dgv_Fix.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 150)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Invalid Edit!")
        End Try
    End Sub

    Private Sub DelInAmt()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                If CreateTBL("Delete From TbFixedAccess Where AID = '" & Dgv_Fix.CurrentRow.Cells(8).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
                    Dgv_Fix.Rows.Remove(Dgv_Fix.CurrentRow)
                    MsgBox("Delete Complete!")
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles uiBtnAdd.Click
        If cboStation.Text = "" Then
            MsgBox("Select Store!")
            Exit Sub
        End If
        'If txtTitle.Text = "" Then
        '    MsgBox("အကြောင်းအရာ !")
        '    Exit Sub
        'End If
        Dim Amt As Double = ChangeNumber(txtAmt.Text)
        Dim PerMonth As Integer = ChangeNumber(txtPerMonth.Text)
        If Amt <= 0 Then
            MsgBox("ငွေ Amount မှားနေသည်။")
            Exit Sub
        End If
        If PerMonth <= 0 Then
            MsgBox("သက်တမ်း မှားနေသည်။")
            Exit Sub
        End If
        Dim Dt As Date = txtSDate.Value
        Dim EDate As Date = Dt.AddMonths(PerMonth)
        'txtEDate.Value = Dt.AddMonths(PerMonth)
        Dim NetAmt As Double = Amt / PerMonth
        'TbFixedAccess AID,IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey
        Dim M_ As String = ""
        'If AID.Text = "" Then
        M_ = M_ & "INSERT INTO TbFixedAccess (IDate,Store,Title,PrdMonth,LstDate,Amount,PerAmt,Remark,rKey) values ('"
        M_ = M_ & txtSDate.Text & "',N'" & cboStation.Text & "',N'Depreciation','" & PerMonth & "','" & EDate.Date & "','" & Amt & "','" & NetAmt & "',N'" & txtRemark.Text & "','" & RegKey & "');"
        'Else
        '    M_ = M_ & "Update TbFixedAccess Set IDate = '" & txtDate.Text & "',Store = N'" & cboStation.Text & "',Title = N'" & txtTitle.Text
        '    M_ = M_ & "',PrdMonth = '" & PerMonth & "',LstDate = '" & txtEDate.Text & "',Amount = '" & Amt & "',PerAmt = '" & NetAmt & "',Remark = N'" & txtRemark.Text & "'  Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
        'End If
        'Shop Balance မှ နုတ် မနုတ် စဉ်းစားရန်
        If CreateTBL(M_) = True Then
            Dim Sq As String = " Where rKey = '" & RegKey & "'"
            ReportSellByDate(Sq & " and IDate = '" & txtDate.Text & "'")
            txtClrs()
        Else
            MsgBox("Fail!")
        End If
    End Sub
    Private Sub txtClrs()
        txtPerMonth.Text = "1"
        txtAmt.Text = "0"
        txtRemark.Text = ""
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        frmFindFix.ShowDialog()
    End Sub
End Class
