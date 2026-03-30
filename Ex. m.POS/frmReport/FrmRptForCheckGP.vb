Imports Newtonsoft.Json.Linq
Imports Spire.Xls.Core.Spreadsheet.ConditionalFormatting

Public Class FrmRptForCheckGP
    Private Sub DgvDesign2(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub FrmRptForCheckGP_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(DGVVr)
        GPforRpt()
        'Last Price,Average,FIFO,LIFO
        Select Case St_GpCalculationType
            Case 0
                DGVVr.Columns(7).HeaderText = "Last Price"
            Case 1
                DGVVr.Columns(7).HeaderText = "Average"
            Case 2
                DGVVr.Columns(7).HeaderText = "FIFO"
            Case 3
                DGVVr.Columns(7).HeaderText = "LIFO"
        End Select

    End Sub
    Public Async Sub GPforRpt()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cboStore") = LoginStore

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("RptPro/GPforRpt_Search", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                Me.Cursor = Cursors.Arrow
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            Dim gp As Double = 0
            Dim saleT As Double = 0
            '(ORDER BY AID ASC) AS Row,IDate,Barcode,StockName,Qty,pQty,Price,PPrice,PPriceLP,FifoPrice,LIFoPrice,Store,AID,ROUND(((Qty - RQty) * ((Price + S.Tax) - Discount)), 2) AS Total From TblSale " +
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                DGVVr.Rows.Clear()
                For i As Integer = 0 To dt.Rows().Count - 1
                    DGVVr.Rows.Add()
                    With DGVVr.Rows(i)
                        .Cells(0).Value = i + 1
                        .Cells(1).Value = dt.Rows(i).Item("IDate").ToString
                        .Cells(2).Value = dt.Rows(i).Item("Barcode").ToString
                        .Cells(3).Value = dt.Rows(i).Item("StockName").ToString
                        .Cells(4).Value = dt.Rows(i).Item("Qty").ToString
                        .Cells(5).Value = dt.Rows(i).Item("Price").ToString
                        .Cells(6).Value = dt.Rows(i).Item("Total").ToString
                        saleT += dt.Rows(i).Item("Total")
                        Select Case St_GpCalculationType
                            Case 0
                                .Cells(7).Value = dt.Rows(i).Item("PPriceLP").ToString
                                .Cells(8).Value = (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("PPriceLP") * dt.Rows(i).Item("pQty"))
                                gp += (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("PPriceLP") * dt.Rows(i).Item("pQty"))
                            Case 1
                                .Cells(7).Value = dt.Rows(i).Item("PPrice").ToString
                                .Cells(8).Value = (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("PPrice") * dt.Rows(i).Item("pQty"))
                                gp += (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("PPrice") * dt.Rows(i).Item("pQty"))
                            Case 2
                                .Cells(7).Value = dt.Rows(i).Item("FifoPrice").ToString
                                .Cells(8).Value = (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("FifoPrice") * dt.Rows(i).Item("pQty"))
                                gp += (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("FifoPrice") * dt.Rows(i).Item("pQty"))
                            Case 3
                                .Cells(7).Value = dt.Rows(i).Item("LIFoPrice").ToString
                                .Cells(8).Value = (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("LIFoPrice") * dt.Rows(i).Item("pQty"))
                                gp += (dt.Rows(i).Item("Price") * (dt.Rows(i).Item("Qty") - dt.Rows(i).Item("RQty"))) - (dt.Rows(i).Item("LIFoPrice") * dt.Rows(i).Item("pQty"))
                        End Select
                        'Last Price,Average,FIFO,LIFO
                        .Cells(9).Value = dt.Rows(i).Item("Store").ToString
                        .Cells(10).Value = dt.Rows(i).Item("AID").ToString

                    End With
                Next
            End If
            Me.Text = "GP Total: " & gp & ", Sale Total: " & saleT

            Me.Cursor = Cursors.Arrow
            'PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
End Class