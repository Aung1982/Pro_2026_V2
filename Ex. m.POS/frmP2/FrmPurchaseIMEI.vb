Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseIMEI
    Public PurchasedIMEI As String
    Public isEditType As Integer
    Public PRtnIMEI As String
    Private Sub DgvDesign(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.Font = Ft10
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White
            .AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke
            .DefaultCellStyle.BackColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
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
    Private Sub FrmPurchaseIMEI_Load(sender As Object, e As EventArgs) Handles Me.Load
        DgvDesign2(SaleDgv)
        DgvDesign(DgvUpper)
        txtIMEI.Focus()
        Load_DGV()

        If isEditType = 1 Or isEditType = 2 Then
            MenuStrip1.Font = Ft11
            MenuStrip1.ForeColor = Color.White
            MenuStrip1.Items.Clear()
            If isEditType = 2 Then MenuStrip1.Items.Add("Edit IMEI, ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_))
            MenuStrip1.Items.Add("IMEI ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
            MenuStrip1.Hide()
        End If

        If isEditType = 2 Or isEditType = 3 Then
            txtIMEI.Enabled = False
        Else
            txtIMEI.Enabled = True
        End If
        PRtnIMEI = ""
    End Sub
    Private Sub Edit_()
        MenuStrip1.Hide()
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
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub Del_Profile()
        MenuStrip1.Hide()
        Try
            PRtnIMEI = PRtnIMEI & SaleDgv.CurrentRow.Cells(0).Value.ToString & "£"
            SaleDgv.Rows.Remove(SaleDgv.CurrentRow)
            lblIMEI.Text = "IMEI: " & CStr(SaleDgv.Rows.Count) & " လုံး"
        Catch ex As Exception
            MsgBox("error: " & ex.Message)
        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles SaleDgv.MouseClick
        Try
            If SaleDgv.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = SaleDgv.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = SaleDgv.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = SaleDgv.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X - 10, e.Y + 60)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub txtIMEI_KeyDown(sender As Object, e As KeyEventArgs) Handles txtIMEI.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                txtIMEI.Text = UnUsedRemove(txtIMEI.Text)
                If txtIMEI.Text = "" Then
                    MsgBox("Fill IMEI")
                    Exit Sub
                End If
                'txtIMEI.Text = Un
                Try
                    ' string Sq = "Select Top(1)  VNo From TblPurchaseIMEI Where rKey = '" + RegKey + "' and IMEI = N'" + txtIMEI + "' and isReturn = '0'";
                    Dim haveIMEI As String = "" ' GetDataFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseIMEIKeyDown/" & DbName & "/" & RegKey & "/" & txtIMEI.Text)
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("txtBarcode") = txtIMEI.Text
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = PostJsonToApi_DT("Purchase/PurchaseIMEIKeyDown_2", jsonToSend)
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
                        For j As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
                            Dim getIMei As String = UC_P2.dt_Src.Rows(j).Item("IMEI_List").ToString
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
        End Select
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

    Private Sub FrmPurchaseIMEI_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        PurchasedIMEI = ""
        For i As Integer = 0 To SaleDgv.Rows.Count - 1
            If SaleDgv.Rows(i).Cells(0).Value.ToString <> "" Then
                PurchasedIMEI = PurchasedIMEI & SaleDgv.Rows(i).Cells(0).Value.ToString & "£"
            End If
        Next
    End Sub
End Class