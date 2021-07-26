Public Class FrmBarcodeSelect

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If DGPurchase.Rows.Count > 1 Then
            With FrmBarcodePrint
                .dgvHeader.Rows.Clear()
                Dim i As Integer = 0
                For j = 0 To DGPurchase.RowCount - 2
                    If DGPurchase.Rows(j).Cells(0).Value = True Then
                        .dgvHeader.Rows.Add()
                        .dgvHeader.Rows(i).Cells(0).Value = DGPurchase.Rows(j).Cells(1).Value
                        .dgvHeader.Rows(i).Cells(1).Value = DGPurchase.Rows(j).Cells(3).Value
                        .dgvHeader.Rows(i).Cells(2).Value = DGPurchase.Rows(j).Cells(4).Value
                        .dgvHeader.Rows(i).Cells(3).Value = DGPurchase.Rows(j).Cells(2).Value
                        i += 1
                    End If
                Next
                DGPurchase.Rows.Clear()
                Me.Close()
                .ShowDialog()
            End With
        End If
    End Sub
End Class