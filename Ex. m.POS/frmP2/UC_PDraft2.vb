
Imports System.Data.SqlClient
Public Class UC_PDraft2
    Public Shared U As UC_PDraft2
    Dim UC_Purchase As UC_P2 = New UC_P2
    'Dim UC_PurchaseOut As UC_POut2 = New UC_POut2
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub CallDraft()
        Try
            ' 'TblPSaveDraft ''Barcode,StockName,Catg,Reorder,UName,BPrice,BDisPer,BDis,SPD1,SPrice1,SPD2,SPrice2,SPD3,SPrice3,SPD4,SPrice4,Qty,Remark,Station,VrNo,Time,IDate,SID,rKey
            '  TblCProfile AID, CName, PhNo, Address, OAmt, rKey

            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            'Dim S_Date As String = "(Select Top(1) IDate From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As Dt,"
            'Dim S_Time As String = "(Select Top(1) Time From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As Tim,"
            Dim S_SName As String = "Max(Time) As Tim,Max(IDate) As Dt,Max(SID) As S_AID,Max(SelectedCurrency) As Cury,(Select Top(1) SName From TblSProfile As D Where D.AID = Max(S.SID)  and rKey = '" & RegKey & "') As SName,"
            'Dim S_AID As String = "(Select Top(1) SID From TblPSaveDraft As D Where D.VrNo = S.VrNo and rKey = '" & RegKey & "') As S_AID,"
            da = New SqlDataAdapter("SELECT " & S_SName & "ROW_NUMBER() OVER(ORDER BY S.VrNo ASC) AS Row,VrNo,Sum(Qty * (BPrice - BDis)) as total,Sum(Qty) As Qt FROM TblPSaveDraft As S Where S.rKey = '" & RegKey & "' group by VrNo", conn)
            da.Fill(ds, "E")
            With DGV_AllList
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 9
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "VrNo"
                    .Columns(2).DataPropertyName = "Dt"
                    .Columns(3).DataPropertyName = "Tim"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "total"
                    .Columns(6).DataPropertyName = "SName"
                    .Columns(7).DataPropertyName = "S_AID"
                    .Columns(7).Visible = False
                    .Columns(8).DataPropertyName = "Cury"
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
        CallDraft()

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf Dele))
        MenuStrip1.Hide()

        DGV_AllList.DefaultCellStyle.Font = Ft10
        DGV_AllList.ColumnHeadersDefaultCellStyle.Font = Ft9b
    End Sub

    Private Sub Dele()
        MenuStrip1.Hide()
        Try
            Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                If CreateTBL("DELETE From TblPSaveDraft Where VrNo = N'" & DGV_AllList.CurrentRow.Cells(1).Value.ToString & "' and rKey = '" & RegKey & "'") = True Then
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
            Form1.UCFormPanel(UC_Purchase, Form1.Panel_Main)
            UC_P2.U.LoadIni()
            UC_P2.U.CallSaveDraft(DGV_AllList.CurrentRow.Cells(1).Value.ToString, DGV_AllList.CurrentRow.Cells(8).Value.ToString)
            UC_POut2.U.OthClick(True)
            UC_POut2.U.InClr()
        End If
    End Sub
End Class

