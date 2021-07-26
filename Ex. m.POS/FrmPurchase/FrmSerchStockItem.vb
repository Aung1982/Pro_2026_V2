Imports System.Data.SQLite

Public Class FrmSerchStockItem
    Dim Cls As UCSale = New UCSale
    Public SelectBCode As String
    Public StName As String
    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        Dim Sq_ As String = ""
        Select Case True
            Case Rad1.Checked
                Sq_ = "StockName like '" & TxtName.Text & "%' and Store = '" & StName & "'"
            Case Rad2.Checked
                Sq_ = "Barcode like '" & TxtName.Text & "%' and Store = '" & StName & "'"
            Case Rad3.Checked
                Sq_ = "Catg like '" & TxtName.Text & "%' and Store = '" & StName & "'"
        End Select
        LoadDGV(Sq_)
    End Sub
    Private Sub LoadDGV(ByVal v1 As String)
        DGVSell.Rows.Clear()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet
        da = New SQLiteDataAdapter("Select * From TblStock Where " & v1, con_off)
        ds = New DataSet()
        da.Fill(ds, "A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                With ds.Tables("A").Rows(0)
                    DGVSell.Rows.Add()
                    'DGVSell.Rows(j).Cells(0).Value = j + 1
                    DGVSell.Rows(j).Cells(0).Value = .Item("Barcode").ToString
                    DGVSell.Rows(j).Cells(1).Value = .Item("StockName").ToString
                    DGVSell.Rows(j).Cells(2).Value = .Item("Catg").ToString
                    DGVSell.Rows(j).Cells(3).Value = .Item("Store").ToString
                    DGVSell.Rows(j).Cells(4).Value = .Item("Qty")
                    DGVSell.Rows(j).Cells(5).Value = .Item("UName").ToString
                End With
            Next
        End If


        'Dim j As Integer = 0
        'Dim UnitKey = StockSale_Table.Select(v1)
        'For Each Ugp In UnitKey
        '    DataGridView1.Rows.Add()
        '    DataGridView1.Rows(j).Cells(0).Value = j + 1
        '    DataGridView1.Rows(j).Cells(1).Value = Ugp.Item("Barcode").ToString
        '    DataGridView1.Rows(j).Cells(2).Value = Ugp.Item("StockName").ToString
        '    DataGridView1.Rows(j).Cells(3).Value = Ugp.Item("Catg").ToString
        '    DataGridView1.Rows(j).Cells(4).Value = Ugp.Item("Store").ToString
        '    DataGridView1.Rows(j).Cells(5).Value = Ugp.Item("Qty")
        '    DataGridView1.Rows(j).Cells(6).Value = Ugp.Item("UName").ToString
        '    j += 1
        'Next
    End Sub
    Private Sub TxtName_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles TxtName.KeyDown
        Try
            Select Case e.KeyData
                Case Keys.Enter
                    SelectBCode = DGVSell.CurrentRow.Cells(1).Value.ToString
                    Me.Close()
                Case Keys.Tab
                    DGVSell.Focus()
                Case Keys.Down
                    If DGVSell.RowCount > 1 Then
                        DGVSell.Focus()
                        DGVSell.Rows(0).Selected = True
                    End If
            End Select
        Catch ex As Exception

        End Try
    End Sub


    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVSell.CellDoubleClick
        Try
            SelectBCode = DGVSell.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    Private Sub DataGridView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles DGVSell.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SelectBCode = DGVSell.CurrentRow.Cells(1).Value.ToString
                Me.Close()
            Case Keys.Up
                If DGVSell.RowCount > 1 And DGVSell.CurrentRow.Index = 0 Then
                    TxtName.Focus()
                End If

        End Select
    End Sub

    Private Sub FrmSerchStockItem_Load(sender As Object, e As EventArgs) Handles Me.Load
        SelectBCode = ""
    End Sub
End Class