Imports Newtonsoft.Json.Linq
Imports Seagull.BarTender.Print

Public Class FrmPurchaseIMEI_Edit
    Public PurchasedIMEI As String
    Public PRtnIMEI As String

    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11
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
            .RowTemplate.Height = 45
        End With
    End Sub
    Private Sub FrmPurchaseIMEI_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(SaleDgv)

        Load_DGV()

        PRtnIMEI = ""
        Me.ControlBox = False
    End Sub
    Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles SaleDgv.CellDoubleClick
        Try
            Dim result As DialogResult = MessageBox.Show("ပြင်ရန် Click(Yes), ဖျက်ရန် Click(No), ပိတ်ရန် Click(Cancel)", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Me.Close()
                Case DialogResult.Yes
                    Edit_()
                Case DialogResult.No
                    Del_Profile()
            End Select
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Edit_()
        Try
            If SaleDgv.CurrentRow.Cells(0).Value.ToString = "" Then
                MsgBox("invalid imei")
                Exit Sub
            End If
            With FrmIMEIEditPurchase

                .txtImei.Text = SaleDgv.CurrentRow.Cells(0).Value.ToString
                .ShowDialog()
            End With
            'SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            'lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Del_Profile()
        Try
            PRtnIMEI = PRtnIMEI & SaleDgv.CurrentRow.Cells(0).Value.ToString & "£"
            SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub Load_DGV()
        SaleDgv.Rows.Clear()
        Dim IMEI() As String = PurchasedIMEI.Split("£")
        If IMEI.Count > 0 Then
            For i As Integer = 0 To IMEI.Count - 2
                If IMEI(i).ToString <> "" Then
                    SaleDgv.Rows.Add()
                    SaleDgv.Rows(i).Cells(0).Value = IMEI(i)
                End If
            Next
            lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        End If
    End Sub

    Private Sub FrmPurchaseIMEI_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        PurchasedIMEI = ""
        For i As Integer = 0 To SaleDgv.Rows.Count - 1
            If SaleDgv.Rows(i).Cells(0).Value.ToString <> "" Then
                PurchasedIMEI = PurchasedIMEI & SaleDgv.Rows(i).Cells(0).Value.ToString & "£"
            End If
        Next
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub
End Class