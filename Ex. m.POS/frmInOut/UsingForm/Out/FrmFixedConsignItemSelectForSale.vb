Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print

Public Class FrmFixedConsignItemSelectForSale
    Public isSelectForSale As Integer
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
            If isSelectForSale = 1 Then
                With FrmSaleDepItem
                    'IDate,FixNetAmount,FixAmount,VNo,Abt,OAID,AID
                    .txtRemark.Text = ""
                    .txtPrvAmount.Text = ""
                    .txtCgnItm.Text = DgvRow.CurrentRow.Cells(3).Value.ToString
                    .txtAmount.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(4).Value.ToString))
                    .TblBlcAID = ChangeNumber(DgvRow.CurrentRow.Cells(5).Value.ToString)
                    .OthAID = ChangeNumber(DgvRow.CurrentRow.Cells(6).Value.ToString)
                    Me.Close()
                End With
            Else
                With FrmStopDepItem
                    .txtRemark.Text = ""
                    .txtPrvAmount.Text = ""
                    .txtCgnItm.Text = DgvRow.CurrentRow.Cells(3).Value.ToString
                    '.txtAmount.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(4).Value.ToString))
                    .TblBlcAID = ChangeNumber(DgvRow.CurrentRow.Cells(5).Value.ToString)
                    .OthAID = ChangeNumber(DgvRow.CurrentRow.Cells(6).Value.ToString)
                    Me.Close()
                End With
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub FrmFixedCogsnItemSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        If x_VrInPoint = True Then
            DgvRow.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(4).DefaultCellStyle.Format = "N0"
        End If

        DgvDesign2(DgvRow)
        loadToday()
    End Sub

    Private Async Sub loadToday()
        Me.Cursor = Cursors.WaitCursor
        Try
            Dim dt As DataTable
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            'jsonObject("isBankLone") = "0"
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("UCFix/getFixedItemForSale", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            '  'IDate,FixNetAmount,FixAmount,VNo,Abt,OAID,AID
            'N'ပုံသေပိုင်ဝယ် (fixed assets)'
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "Abt"
                    .Columns(4).DataPropertyName = "FixNetAmount"
                    .Columns(5).DataPropertyName = "AID"
                    .Columns(6).DataPropertyName = "OAID"
                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(FixNetAmount)", "")
                    R("FixNetAmount") = r1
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
    End Sub


End Class