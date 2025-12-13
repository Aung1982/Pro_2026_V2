Imports Newtonsoft.Json.Linq

Public Class FrmPrepaidReceivedList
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
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
        Try
            With FrmPrepaidReceivedPaid
                .txtOName.Text = DgvRow.CurrentRow.Cells(3).Value.ToString
                .txtAmount.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(5).Value.ToString))
                .txtPaidAmt.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(6).Value.ToString))
                .PaidAID = ChangeNumber(DgvRow.CurrentRow.Cells(7).Value.ToString)
                .OthAID = ChangeNumber(DgvRow.CurrentRow.Cells(8).Value.ToString)
                .txtCgnItm.Text = DgvRow.CurrentRow.Cells(2).Value.ToString
                .txtRemark.Text = DgvRow.CurrentRow.Cells(4).Value.ToString()
                Me.Close()
            End With

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub FrmFixedCogsnItemSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        If x_VrInPoint = True Then
            DgvRow.Columns(5).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(6).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(5).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(6).DefaultCellStyle.Format = "N0"
        End If
        DgvDesign2(DgvRow)
        loadToday()
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub loadToday()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isExpenses") = "0"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT("Cash/getPrepaidExpRecv_Rcv", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            ' //TblPreExpRecv        TOP (200) AID, BlcAID, IDate, ItmName, Amount, Remark, OAID, rKey, Store, isOpening, isExpenses
            'N'ပုံသေပိုင်ဝယ် (fixed assets)'
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "ItmName"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Remark"
                    .Columns(5).DataPropertyName = "RcveAmount"
                    .Columns(6).DataPropertyName = "RcvePaid"
                    .Columns(7).DataPropertyName = "AID"
                    .Columns(8).DataPropertyName = "OAID"
                    .Columns(9).DataPropertyName = "BlcAID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(RcveAmount)", "")
                    Dim r3 As Double = dt.Compute("SUM(RcvePaid)", "")
                    R("RcveAmount") = r1
                    R("RcvePaid") = r3
                    dt.Rows.Add(R)
                    .DataSource = dt
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox("message: " & ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
End Class