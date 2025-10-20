Public Class FrmReportExpiredDate
    Public ExipredDate As String
    Private Sub DesignDGV(ByVal dgv As DataGridView)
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
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub

    Private Sub FrmReportExpiredDate_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(SaleDgv)
        Load_DGV()
    End Sub
    Private Sub Load_DGV()
        'ဒီကစရေးရန်
        'isIMEI
        'isExpire
        'isConsin
        ' Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
        SaleDgv.Rows.Clear()
        Dim IMEI() As String = ExipredDate.Split("£")
        If IMEI.Count > 0 Then
            For i As Integer = 0 To IMEI.Count - 2
                If IMEI(i).ToString <> "" Then
                    SaleDgv.Rows.Add()
                    SaleDgv.Rows(i).Cells(0).Value = IMEI(i)
                End If
            Next
            'lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        End If
    End Sub

End Class