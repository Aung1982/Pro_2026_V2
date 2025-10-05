Imports System.Data.Entity.Migrations
Imports System.Data.SqlClient

Public Class FrmFindPVrNo
    Public GetvrNo As String
    Private Sub TxtName_TextChanged(sender As Object, e As EventArgs) Handles TxtName.TextChanged
        'Dim Sq_ As String = " Where S.rKey = '" & RegKey & "'"
        If cboStore.Text <> "" Then
            'Sq_ = Sq_ & " and S.Store = N'" & cboStore.Text & "'"
        Else
            MsgBox("Select Store!")
            Exit Sub
        End If
        'If cboStore.Text <> "" Then
        '    Sq_ = Sq_ & " and S.Store = N'" & cboStore.Text & "'"
        'End If
        'Sq_ = Sq_ & " and S.IDate = '" & txtDate.Text & "'"
        'If cboDoType.Text <> "" Then
        '    Select Case cboDoType.Text
        '        Case "ဘောက်ချာနံပါတ်"
        '            Sq_ = Sq_ & " and S.VNo Like N'" & TxtName.Text & "%'"
        '        Case "Barcode"
        '            Sq_ = Sq_ & " and S.Barcode Like N'" & TxtName.Text & "%'"
        '        Case "အမျိုးအမည်"
        '            Sq_ = Sq_ & " and S.StockName Like N'" & TxtName.Text & "%'"
        '        Case "ကုန်သွင်းသူ"
        '            Sq_ = Sq_ & " and S.SID = (Select Top(1) AID From TblSProfile Where SName = N'" & TxtName.Text & "' and rKey = '" & RegKey & "')"
        '    End Select
        'End If
        'ReportSellByDate(Sq_)
        ReportSellByDate()
    End Sub

    Private Sub FrmFindPVrNo_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVSell)
        DGVSell.Columns(7).HeaderText = "ကျသင့်ငွေ (" & Std_Currency & ")"
        GetvrNo = ""
        DGVSell.DataSource = Nothing
        TxtName.Text = ""
        cboStore.Text = LoginStore
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(153, 153, 153)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke

            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub
    Private Sub DGVSell_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGVSell.CellDoubleClick
        Try
            GetvrNo = DGVSell.CurrentRow.Cells(1).Value.ToString
            Me.Close()
        Catch ex As Exception
        End Try
    End Sub
    Public Sub ReportSellByDate()
        Try


            Dim cbotype As String = "All"

            If cboDoType.Text <> "" Then cbotype = cboDoType.Text

            Dim Name As String = "All"

            If TxtName.Text <> "" Then Name = TxtName.Text

            Dim SDate As String = ConvertandSplit(txtDate.Text)
            Dim dt As DataTable
            dt = Api_DtTable("http://150.95.89.109:8090/api/Sale/ReportSellByDate_FindPVrNo/" & cboStore.Text & "/" & SDate & "/" & cbotype & "/" & Name & "/" & RegKey)

            With DGVSell
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 10
                    .Columns(0).DataPropertyName = "IDate"
                    .Columns(1).DataPropertyName = "VNo"
                    .Columns(2).DataPropertyName = "Barcode"
                    .Columns(3).DataPropertyName = "StockName"
                    .Columns(4).DataPropertyName = "Qt"
                    .Columns(5).DataPropertyName = "BPrice"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "FTotal"
                    If Std_Currency <> "" Then
                        .Columns(7).Visible = True
                    Else
                        .Columns(7).Visible = False
                    End If
                    .Columns(8).DataPropertyName = "Store"
                    .Columns(9).DataPropertyName = "SName"
                    .DataSource = dt

                End If
            End With

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    'Public Sub ReportSellByDate(ByVal v1 As String)
    '    Try
    '        Dim da As SqlDataAdapter
    '        Dim ds As New DataSet
    '        Dim SupName As String = "(Select Top(1) D1.SName from TblSProfile As D1 where D1.AID = S.SID And rKey = '" & RegKey & "') As SName,"
    '        Dim P_Std As String = "CASE WHEN  FPrice > 0 THEN FPrice ELSE Price END As BPrice,"
    '        Dim Sq_ As String = "Select " & SupName & P_Std & "Price,FPrice,Barcode,StockName,Store,IDate,VNo,(Qty) As Qt,"
    '        Sq_ = Sq_ & "(Qty * Price) as Total,(Qty * FPrice) as FTotal from TblPurchase As S " & v1

    '        Dim cbotype As String = "All"

    '        If cboDoType.Text <> "" Then cbotype = cboDoType.Text
    '        da = New SqlDataAdapter(Sq_, conn)
    '        da.Fill(ds, "E")
    '        With DGVSell
    '            .DataSource = Nothing
    '            If ds.Tables("E").Rows().Count > 0 Then
    '                .AutoGenerateColumns = False
    '                .ColumnCount = 10
    '                .Columns(0).DataPropertyName = "IDate"
    '                .Columns(1).DataPropertyName = "VNo"
    '                .Columns(2).DataPropertyName = "Barcode"
    '                .Columns(3).DataPropertyName = "StockName"
    '                .Columns(4).DataPropertyName = "Qt"
    '                .Columns(5).DataPropertyName = "BPrice"
    '                .Columns(6).DataPropertyName = "Total"
    '                .Columns(7).DataPropertyName = "FTotal"
    '                If Std_Currency <> "" Then
    '                    .Columns(7).Visible = True
    '                Else
    '                    .Columns(7).Visible = False
    '                End If
    '                .Columns(8).DataPropertyName = "Store"
    '                .Columns(9).DataPropertyName = "SName"
    '                .DataSource = ds.Tables("E")

    '            End If
    '        End With

    '    Catch ex As Exception
    '        MsgBox("Error: " & ex.Message)
    '    End Try
    'End Sub
End Class