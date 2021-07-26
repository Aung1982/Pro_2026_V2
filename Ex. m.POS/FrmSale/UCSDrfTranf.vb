Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class UCSDrfTranf
    Public Shared U As UCSDrfTranf
    Dim UC_Sale As UCSale = New UCSale

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub CallDraft()
        Try
            'TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time,CID,CrStd,rKey,pSize,DpyQty,Total,DpyPrice) values ('"

            Dim da As SqliteDataAdapter
            Dim ds As New DataSet
            'Dim S_Date As String = "(Select Top(1) IDate From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As Dt,"
            'Dim S_Time As String = "(Select Top(1) Time From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As Tim,"
            '(Select Top(1) CName From TblCProfile As D Where D.AID = Max(S.CID)  and rKey = '" & RegKey & "') As SName,"
            Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(CID) As S_AID,CName,"
            'Dim S_AID As String = "(Select Top(1) SID From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As S_AID,"
            da = New SQLiteDataAdapter("SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (Price - Discount)) as total,Sum(Qty) As Qt FROM TblSSaveDraft As S  group by VrNo", con_off)
            da.Fill(ds, "E")
            With DGV_AllList
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "VrNo"
                    .Columns(2).DataPropertyName = "Dt"
                    .Columns(3).DataPropertyName = "Tim"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "total"
                    .Columns(6).DataPropertyName = "CName"
                    .Columns(7).DataPropertyName = "S_AID"
                    .Columns(7).Visible = False
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
        Catch ex As Exception
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGPurchase_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGV_AllList.MouseClick
        Try
            If DGV_AllList.Rows.Count > 1 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_AllList.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_AllList.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_AllList.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 90)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub LoadIni()
        DGV_AllList.DefaultCellStyle.Font = Ft10b
        DGV_AllList.ColumnHeadersDefaultCellStyle.Font = Ft10b
        CallDraft()

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        DGV_AllList.DefaultCellStyle.Font = Ft10
        DGV_AllList.ColumnHeadersDefaultCellStyle.Font = Ft10b
    End Sub

    Private Sub Dele()
        'TblSSaveDraft (IDate,VrNo,StockName,Qty,BCode,Catg,Discount,Price,Store,SaleType,UName,Services,Time,CID,CrStd,rKey,pSize,DpyQty,Total,DpyPrice) values ('"
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                If CreateTBL("DELETE From TblSSaveDraft Where VrNo = '" & DGV_AllList.CurrentRow.Cells(1).Value.ToString & "'") = True Then
                    DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                    MsgBox("Delete Complete")
                Else
                    MsgBox("Delete Fail!")
                End If
            Else
                Exit Sub
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub DGPurchase_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        If DGV_AllList.CurrentRow.Cells(1).Value.ToString <> "" Then
            Form1.UCFormPanel(UC_Sale, Form1.Panel_Main)
            UC_Sale.LoadSaleSetting()
            UC_Sale.CallSaveDraft(DGV_AllList.CurrentRow.Cells(1).Value.ToString, DGV_AllList.CurrentRow.Cells(6).Value.ToString)
            UCSaleOut.U.OthClick(True)
            UCSaleOut.U.InClr()
            UCSaleOut.U.PnlTran.Visible = False
        End If
    End Sub


End Class


