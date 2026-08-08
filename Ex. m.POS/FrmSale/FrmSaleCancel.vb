Imports Newtonsoft.Json.Linq

Public Class FrmSaleCancel
    Dim UC_Sale As UCSale = New UCSale
    Private Async Sub FindVrNo()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Store") = LoginStore
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Sale/FindAllVrNo_ForSaleCancel", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            ' //IDate,VNo,CustomerName,VouTotal
            With DgvVr
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 4
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "CustomerName"
                    .Columns(3).DataPropertyName = "VouTotal"
                    .DataSource = dt
                End If
            End With
        Catch Ex As Exception

        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub FrmSaleCancel_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DgvVr)

        If x_VrInPoint = True Then
            DgvVr.Columns(3).DefaultCellStyle.Format = "N2"
        Else
            DgvVr.Columns(3).DefaultCellStyle.Format = "N0"
        End If
    End Sub

    Private Sub FrmSaleCancel_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        FindVrNo()
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 68
        End With
    End Sub

    Private Sub DgvVr_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvVr.CellDoubleClick
        Try
            Dim VNo As String = DgvVr.CurrentRow.Cells(1).Value.ToString
            If VNo <> "" Then
                Try
                    Dim DoYes As Boolean = False
                    With FrmIsSaleCancelYesNo
                        .vNo = VNo
                        .ShowDialog()
                        DoYes = .isYes
                    End With

                    If DoYes Then
                        Me.Close()
                        UC_Sale.CallCancelSale(VNo)
                    End If
                Catch ex As Exception

                End Try
            Else
                MsgBox("No Voucher no!")
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class