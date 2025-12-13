Imports System.Data.SqlClient

Public Class FrmSaYanForFixed
    Public SY_AID As String
    Public SY_Qry As String

    Private Sub FrmSaYanForFixed_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        txtNetAmt.Text = ""
        DgvDesign2(DgvRow)
        AddHandler DgvRow.CellContentClick, AddressOf Dgv_Refund_CellContentClick
        loadToday()
        Cal_Consign_Cash()

        If x_VrInPoint = True Then
            DgvRow.Columns(3).DefaultCellStyle.Format = "N2"
            DgvRow.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DgvRow.Columns(3).DefaultCellStyle.Format = "N0"
            DgvRow.Columns(4).DefaultCellStyle.Format = "N0"
        End If
        Me.Cursor = Cursors.Arrow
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

    Private Sub loadToday()
        Try
            '' FrmFixedAssets.OName = txtSCName.Text
            ''FrmFixedAssets.OAID = cAID
            'Dim Sq_ As String = "Select CashAccount,bankName,OutAmt,OutAmt_b,Abt,AID,1 as std From TblBalance Where rKey = '" & RegKey &
            '    "' and isSYFixedUsed = '0' and (OutAmt > 0 or OutAmt_b > 0) and Type = 'SyFixed' and OAID = '" & FrmFixedAssets.OAID & "'"
            'Dim da As SqlDataAdapter
            'Dim ds As New DataSet
            'da = New SqlDataAdapter(Sq_, conn)
            'da.Fill(ds, "E")
            Dim dt As DataTable = Api_DtTable("http://" & ApiUrl & "/api/Cash/FrmSayanForFixed_loadToday/" & DbName & "/" & RegKey & "/" & FrmFixedAssets.OAID)
            With DgvRow
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 7
                    .Columns(0).DataPropertyName = "CashAccount"
                    .Columns(1).DataPropertyName = "bankName"
                    .Columns(2).DataPropertyName = "Abt"
                    .Columns(3).DataPropertyName = "OutAmt"
                    .Columns(4).DataPropertyName = "OutAmt_b"
                    .Columns(5).DataPropertyName = "std"
                    .Columns(6).DataPropertyName = "AID"
                    'Dim R As DataRow = ds.Tables("E").NewRow
                    'Dim r1 As Double = ds.Tables("E").Compute("SUM(OutAmt)", "")
                    'Dim r2 As Double = ds.Tables("E").Compute("SUM(OutAmt_b)", "")
                    'R("bankName") = "Total"
                    'R("OutAmt") = r1
                    'R("OutAmt_b") = r2
                    'ds.Tables("E").Rows.Add(R)
                    .DataSource = dt
                    'If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    '.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    '.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With

        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub Dgv_Refund_CellContentClick(sender As System.Object, e As DataGridViewCellEventArgs) ' Handles DataGridView1.CellContentClick
        Try
            Dim senderGrid = DirectCast(sender, DataGridView)
            If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewCheckBoxColumn AndAlso
            e.RowIndex >= 0 Then
                Dim chk As Boolean = DgvRow.CurrentRow.Cells(5).Value
                If e.ColumnIndex = 5 Then
                    If chk Then
                        DgvRow.CurrentRow.Cells(5).Value = False
                    Else
                        DgvRow.CurrentRow.Cells(5).Value = True
                    End If
                    Cal_Consign_Cash()
                End If
            End If
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub Cal_Consign_Cash() 'ByVal isChk As Boolean)
        Try
            Dim cAmt As Double = 0
            Dim bAmt As Double = 0
            For i As Integer = 0 To DgvRow.Rows.Count - 1
                With DgvRow.Rows(i)
                    Dim isChk As Boolean = DgvRow.Rows(i).Cells(5).Value
                    If isChk Then
                        cAmt += DgvRow.Rows(i).Cells(3).Value
                        bAmt += DgvRow.Rows(i).Cells(4).Value
                    End If
                End With
            Next
            txtNetAmt.Text = Tp(cAmt + bAmt)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub getData() 'ByVal isChk As Boolean)
        Try
            SY_AID = ""
            SY_Qry = ""
            For i As Integer = 0 To DgvRow.Rows.Count - 1
                With DgvRow.Rows(i)
                    Dim isChk As Boolean = DgvRow.Rows(i).Cells(5).Value
                    If isChk Then
                        SY_AID = SY_AID & DgvRow.Rows(i).Cells(6).Value.ToString & "#"
                        'SY_Qry = SY_Qry & "Update TblBalance Set isSYFixedUsed = '1' Where AID = '" & DgvRow.Rows(i).Cells(6).Value.ToString & "' and rKey = '" & RegKey & "';"
                        SY_Qry = SY_Qry & DgvRow.Rows(i).Cells(6).Value.ToString & "+"
                    End If
                End With
            Next
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        getData()
        Me.Close()
    End Sub
End Class