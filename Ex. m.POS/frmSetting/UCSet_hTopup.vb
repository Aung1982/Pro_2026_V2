Imports System.Data.SqlClient
Public Class UCSet_hTopup
    Public Shared U As UCSet_hTopup
    Public Shared Dgv_Acc As DataGridView
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        DgvTopup.DefaultCellStyle.Font = Ft9b
        DgvTopup.ColumnHeadersDefaultCellStyle.Font = Ft9b

        Dgv_Acc = Me.DgvTopup
        ReportSellByDate()
    End Sub
    Public Sub ReportSellByDate()
        Try
            'TblLog Action,Date,DTime,Remark,Usr
            Dim da As SqlDataAdapter
            Dim ds As New DataSet
            Dim Sq_ As String = "Select ROW_NUMBER() OVER(ORDER BY AID ASC) AS Row,AccNo,IDate,RegPhNo,TopUp,OTP,TopUpAmt,ITime,TupRate,rKey from tblTopUpRcd Where rKey = '" & RegKey & "' Order By AID DESC"
            da = New SqlDataAdapter(Sq_, conn)
            da.Fill(ds, "E")
            With DgvTopup
                .DataSource = Nothing
                If ds.Tables("E").Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 8
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "ITime"
                    .Columns(3).DataPropertyName = "RegPhNo"
                    .Columns(4).DataPropertyName = "AccNo"
                    .Columns(5).DataPropertyName = "OTP"
                    .Columns(6).DataPropertyName = "TopUpAmt"
                    .Columns(7).DataPropertyName = "TupRate"
                    .DataSource = ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft9b
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
End Class
