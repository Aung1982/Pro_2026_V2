Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print

Public Class FrmFixedCogsnItemSelect
    Private _targetUC As UC_FixedAssets_ConsignPaid
    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(targetUC As UC_FixedAssets_ConsignPaid)
        Me.New()
        _targetUC = targetUC
    End Sub

    Private Sub DataGridView2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub

            If _targetUC Is Nothing Then
                MessageBox.Show("Data ပို့မည့် UserControl မတွေ့ပါ။", "Fixed Asset", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            Dim row As DataGridViewRow = DgvRow.Rows(e.RowIndex)
            With _targetUC
                .txtOName.Text = Convert.ToString(row.Cells(3).Value)
                .txtAmount.Text = Tp(ChangeNumber(Convert.ToString(row.Cells(6).Value)))
                .txtPaidAmt.Text = Tp(ChangeNumber(Convert.ToString(row.Cells(7).Value)))
                .FixCgnAID = ChangeNumber(Convert.ToString(row.Cells(8).Value))
                .OthAID = ChangeNumber(Convert.ToString(row.Cells(9).Value))
                .txtCgnItm.Text = Convert.ToString(row.Cells(2).Value)
                .txtRemark.Text = Convert.ToString(row.Cells(4).Value)
            End With

            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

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
    'Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
    '    Try

    '        With FrmFixedConsignPaid
    '            .txtOName.Text = DgvRow.CurrentRow.Cells(3).Value.ToString
    '            .txtAmount.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(6).Value.ToString))
    '            .txtPaidAmt.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(7).Value.ToString))
    '            .FixCgnAID = ChangeNumber(DgvRow.CurrentRow.Cells(8).Value.ToString)
    '            .OthAID = ChangeNumber(DgvRow.CurrentRow.Cells(9).Value.ToString)
    '            .txtCgnItm.Text = DgvRow.CurrentRow.Cells(2).Value.ToString
    '            .txtRemark.Text = DgvRow.CurrentRow.Cells(4).Value.ToString()
    '            Me.Close()
    '        End With
    '        With UC_FixedAssets_ConsignPaid
    '            .txtOName.Text = DgvRow.CurrentRow.Cells(3).Value.ToString
    '            .txtAmount.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(6).Value.ToString))
    '            .txtPaidAmt.Text = Tp(ChangeNumber(DgvRow.CurrentRow.Cells(7).Value.ToString))
    '            .FixCgnAID = ChangeNumber(DgvRow.CurrentRow.Cells(8).Value.ToString)
    '            .OthAID = ChangeNumber(DgvRow.CurrentRow.Cells(9).Value.ToString)
    '            .txtCgnItm.Text = DgvRow.CurrentRow.Cells(2).Value.ToString
    '            .txtRemark.Text = DgvRow.CurrentRow.Cells(4).Value.ToString()
    '            Me.Close()
    '        End With
    '    Catch ex As Exception
    '        MsgBox(ex.Message)
    '    End Try
    'End Sub
    Private Sub FrmFixedCogsnItemSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        If x_VrInPoint = True Then
            DgvRow.Columns(5).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(6).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(7).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(5).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(6).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(7).DefaultCellStyle.Format = "N0"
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
            jsonObject("isBankLone") = "0"
            Dim jsonToSend As String = jsonObject.ToString()
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = Await PostJsonToApi_DT("UCFix/getFixedConsignItem", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            'IDate,OAID,BlcAID,AID,FixedName,Remark,NetAmount,Amount,Paid,CName
            'N'ပုံသေပိုင်ဝယ် (fixed assets)'
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 11
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "FixedName"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Remark"
                    .Columns(5).DataPropertyName = "Amount"
                    .Columns(6).DataPropertyName = "NetAmount"
                    .Columns(7).DataPropertyName = "Paid"
                    .Columns(8).DataPropertyName = "AID"
                    .Columns(9).DataPropertyName = "OAID"
                    .Columns(10).DataPropertyName = "BlcAID"

                    Dim R As DataRow = dt.NewRow
                    Dim r1 As Double = dt.Compute("SUM(Amount)", "")
                    Dim r2 As Double = dt.Compute("SUM(NetAmount)", "")
                    Dim r3 As Double = dt.Compute("SUM(Paid)", "")
                    R("Amount") = r1
                    R("NetAmount") = r2
                    R("Paid") = r3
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