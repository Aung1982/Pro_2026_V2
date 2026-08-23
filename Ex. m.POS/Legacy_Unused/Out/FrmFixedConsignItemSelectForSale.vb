Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print

Public Class FrmFixedConsignItemSelectForSale
    Public isSelectForSale As Integer

    Private _targetSale As UC_FixedAssets_Sale
    Private _targetStop As UC_FixedAssets_Stop

    Public Sub New()
        InitializeComponent()
    End Sub

    'Fixed Asset Sale ကနေ ဖွင့်ရန်
    Public Sub New(targetUC As UC_FixedAssets_Sale)
        Me.New()
        _targetSale = targetUC
        isSelectForSale = 1
    End Sub

    'Fixed Asset Stop ကနေ ဖွင့်ရန်
    Public Sub New(targetUC As UC_FixedAssets_Stop)
        Me.New()
        _targetStop = targetUC
        isSelectForSale = 0
    End Sub

    Private Sub DataGridView2_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvRow.CellDoubleClick
        Try
            If e.RowIndex < 0 Then Exit Sub
            Dim row As DataGridViewRow = DgvRow.Rows(e.RowIndex)
            If isSelectForSale = 1 Then
                If _targetSale Is Nothing Then
                    MessageBox.Show("Data ပို့မည့် Fixed Asset Sale Control မတွေ့ပါ။", "Fixed Asset", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                With _targetSale
                    .txtRemark.Text = ""
                    .txtPrvAmount.Text = ""
                    .txtCgnItm.Text = Convert.ToString(row.Cells(3).Value)
                    .txtAmount.Text = Tp(ChangeNumber(Convert.ToString(row.Cells(4).Value)))
                    .TblBlcAID = ChangeNumber(Convert.ToString(row.Cells(5).Value))
                    .OthAID = ChangeNumber(Convert.ToString(row.Cells(6).Value))
                End With
            Else
                If _targetStop Is Nothing Then
                    MessageBox.Show("Data ပို့မည့် Fixed Asset Stop Control မတွေ့ပါ။", "Fixed Asset", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                With _targetStop
                    .txtRemark.Text = ""
                    .txtPrvAmount.Text = ""
                    .txtCgnItm.Text = Convert.ToString(row.Cells(3).Value)
                    'လိုအပ်လျှင် Amount ထည့်ပါ
                    '.txtAmount.Text = Tp(ChangeNumber(  Convert.ToString(row.Cells(4).Value)  ))
                    .TblBlcAID = ChangeNumber(Convert.ToString(row.Cells(5).Value))
                    .OthAID = ChangeNumber(Convert.ToString(row.Cells(6).Value))
                End With
            End If
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Fixed Asset", MessageBoxButtons.OK, MessageBoxIcon.Error)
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