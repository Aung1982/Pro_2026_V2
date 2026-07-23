Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseIMEI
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
        txtIMEI.Focus()
        Load_DGV()
        'Me.ControlBox = False
        PRtnIMEI = ""
    End Sub
    'Private Sub SaleDgv_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles SaleDgv.CellDoubleClick
    '    Try
    '        Dim d2 As Integer = MessageBox.Show("You want to delete Draft?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            Del_Profile()
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub Del_Profile()
        Try
            PRtnIMEI = PRtnIMEI & SaleDgv.CurrentRow.Cells(0).Value.ToString & "£"
            SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtIMEI_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIMEI.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SaveIMEI()
        End Select
    End Sub
    Private Sub SaveIMEI()
        txtIMEI.Text = UnUsedRemove(txtIMEI.Text)
        If txtIMEI.Text = "" Then
            MsgBox("Fill IMEI")
            Exit Sub
        End If
        Try
            Dim haveIMEI As String = ""
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("txtBarcode") = txtIMEI.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/PurchaseIMEIKeyDown_2", jsonToSend)
            If api.Success Then
                haveIMEI = api.val_1
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If haveIMEI <> "" Then
                haveIMEI = " Vou. No. " & haveIMEI
            End If
            'Dim isHave As Boolean = False
            If haveIMEI = "" Then
                For i As Integer = 0 To SaleDgv.Rows.Count - 1
                    If txtIMEI.Text = SaleDgv.Rows(i).Cells(0).Value.ToString Then
                        haveIMEI = "ထည့်သွင်းပြီးသော IMEI ဖြစ်ပါသည်"
                        Exit For
                    End If
                Next
            End If
            'Check From DtSrc
            If haveIMEI = "" Then
                For j As Integer = 0 To UCPurchase.dt_Src.Rows.Count - 1
                    Dim getIMei As String = UCPurchase.dt_Src.Rows(j).Item("IMEI_List").ToString
                    If getIMei <> "" Then
                        Dim IMEI() As String = getIMei.Split("£")
                        If IMEI.Count > 0 Then
                            For i As Integer = 0 To IMEI.Count - 2
                                If IMEI(i).ToString <> "" Then
                                    If txtIMEI.Text = IMEI(i).ToString Then
                                        haveIMEI = "ထည့်သွင်းပြီးသော IMEI ဖြစ်ပါသည်"
                                        Exit For
                                    End If
                                End If
                            Next
                        End If
                    End If
                Next
            End If

            If haveIMEI = "" Then
                SaleDgv.Rows.Add()
                Dim ct As Integer = SaleDgv.Rows.Count - 1
                SaleDgv.Rows(ct).Cells(0).Value = txtIMEI.Text
            Else
                MsgBox("စာရင်းသွင်းပြီးသာ IMEI ဖြစ်ပါသည်။" & haveIMEI)
            End If
            txtIMEI.Text = ""
            lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        Catch ex As Exception
            MsgBox("message: " & ex.Message)
        End Try
    End Sub
    Private Sub Load_DGV()
        'ဒီကစရေးရန်
        'isIMEI
        'isExpire
        'isConsin
        ' Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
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
    Private Sub SaleDgv_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles SaleDgv.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If SaleDgv.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.delete_in_dgv_7_2026
            e.FormattingApplied = True
            'ElseIf Dgv.Columns(e.ColumnIndex).Name = "Column7" Then
            '    e.Value = My.Resources.Resources.delete_in_dgv_7_2026
            '    e.FormattingApplied = True
        End If
    End Sub
    Private Sub SaleDgv_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles SaleDgv.CellClick
        Dim senderGrid = DirectCast(sender, DataGridView)
        Dim b_ As String = SaleDgv.CurrentRow.Cells(1).Value.ToString
        Try
            If b_ <> "" Then
                If TypeOf senderGrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 Then
                    Del_Profile()
                End If
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub FrmPurchaseIMEI_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        PurchasedIMEI = ""
        For i As Integer = 0 To SaleDgv.Rows.Count - 1
            If SaleDgv.Rows(i).Cells(0).Value.ToString <> "" Then
                PurchasedIMEI = PurchasedIMEI & SaleDgv.Rows(i).Cells(0).Value.ToString & "£"
            End If
        Next
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SaveIMEI()
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class