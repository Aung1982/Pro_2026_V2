Imports System.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Drawing.Printing
Public Class FrmBarcodePrint
    Private JfyPtr As Double = 0
    Dim StatusA5 As Boolean
    Dim StatusA5Pn As Integer
#Region "Declaration"

    'Public dtReport As DataSet1.MySetDataTable = New DataSet1.MySetDataTable()
    'Public dtReport As DataSet1.MyS
    Dim Value As Integer = 0
    Dim RowStateStatus As Boolean = False
    Dim b As BarcodeLib.Barcode = New BarcodeLib.Barcode()
    Dim T As BarcodeLib.TYPE = BarcodeLib.TYPE.UNSPECIFIED
#End Region

#Region "Event"

    Private Sub FrmPrint_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cboEncodeType.Text = "Code 93"
        T = BarcodeLib.TYPE.CODE39

        JfyPtr = ChangeNumber(Config_JustifyPrinter) '
        'ReadFromDLL("JustifyPrinter.dll"))
        txtCry.Text = JfyPtr

        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("DELETE (ဖျက်ရန်)", Nothing, New EventHandler(AddressOf DeleteRItem))
        MenuStrip1.Hide()
    End Sub
    Private Sub DeleteRItem()
        MenuStrip1.Hide()
        Try
            If dgvHeader.CurrentRow.Cells(0).Value.ToString <> "" Then
                Dim d2 As Integer = MessageBox.Show("Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    dgvHeader.Rows.Remove(dgvHeader.CurrentRow)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub dgvHeader_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles dgvHeader.MouseClick
        Try
            Dim hitTestInfo As DataGridView.HitTestInfo
            Dim RIndex As Integer = dgvHeader.Rows.GetRowCount(DataGridViewElementStates.Displayed)
            Dim IndexRow As Integer
            If RIndex > 0 Then
                For i As Integer = 0 To RIndex - 1
                    IndexRow = dgvHeader.CurrentRow.Index
                Next
            End If
            If (e.Button = Windows.Forms.MouseButtons.Right) Then
                hitTestInfo = dgvHeader.HitTest(e.X, e.Y)
                If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                    MenuStrip1.Location = New Point(e.X, e.Y + 10)
                    MenuStrip1.Show()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub btnOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnOK.Click
        'Try
        DataGridView1.Rows.Clear()
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then
            For Row As Integer = 0 To dgvHeader.RowCount - 2
                ADD_DGV_Qty(ChangeNumber(dgvHeader.Rows(Row).Cells("Qty").Value.ToString), dgvHeader.Rows(Row).Cells(0).Value.ToString, dgvHeader.Rows(Row).Cells(2).Value.ToString, dgvHeader.Rows(Row).Cells(3).Value.ToString)
            Next
        End If
        ToPrintBouchar(GetRoc())

    End Sub


    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        Try
            '  FrmReportViewer.ShowDialog()
            ToPrintBouchar(GetRoc())
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        Me.dgvHeader.Rows.Clear()
        'dtReport.Clear()
        PicBarcode.Image = Nothing
        cboEncodeType.Text = "Code 39"
        b.ForeColor = Color.Black
        b.BackColor = Color.White
        dgvDetail.DataSource = Nothing ' dtReport
        T = BarcodeLib.TYPE.CODE39
    End Sub

    Private Sub btnForeColor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim CDialog As ColorDialog = New ColorDialog()
        If CDialog.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.b.ForeColor = CDialog.Color
        End If
    End Sub

    Private Sub btnBackColor_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim CDialog As ColorDialog = New ColorDialog()
        If CDialog.ShowDialog() = Windows.Forms.DialogResult.OK Then
            Me.b.BackColor = CDialog.Color
        End If
    End Sub

#End Region

#Region "Utilities Function"

    'Private Sub Fun_CreateDataTable(ByVal Total As Integer)
    '    Try
    '        Dim StrArray(Total) As String
    '        Dim StrName(Total) As String
    '        Dim StrItem(Total) As String
    '        Dim Count As Integer = dgvHeader.RowCount
    '        Dim RowIndex As Integer = 0
    '        For I As Integer = 0 To Count - 1
    '            If dgvHeader.Rows(I).Cells("Qty").Value <> Nothing And dgvHeader.Rows(I).Cells("Qty").Value <> 0 Then
    '                For J As Integer = 0 To dgvHeader.Rows(I).Cells("Qty").Value - 1
    '                    StrArray(RowIndex) = dgvHeader.Rows(I).Cells("Barcode").Value.ToString()
    '                    If (dgvHeader.Rows(I).Cells("OtherValue").Value <> Nothing) Then
    '                        StrName(RowIndex) = dgvHeader.Rows(I).Cells("OtherValue").Value.ToString()
    '                        StrItem(RowIndex) = dgvHeader.Rows(I).Cells("Column1").Value.ToString()
    '                    Else
    '                        StrName(RowIndex) = ""
    '                        StrItem(RowIndex) = ""
    '                    End If
    '                    RowIndex += 1
    '                Next
    '            End If
    '        Next

    '        dtReport.Clear()
    '        dtReport.Rows.Add()
    '        dtReport.Columns("No 9").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 8").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 7").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 6").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 5").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 4").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 3").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 2").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        dtReport.Columns("No 1").DefaultValue = ImageToByte(PicBarcode.ErrorImage)
    '        Dim Column As Integer = 0
    '        Dim Column2 As Integer = 9
    '        Dim AIndex As Integer = 0
    '        Dim EncodeValue As String = ""
    '        For ArrCount As Integer = 0 To StrArray.Length - 1
    '            Select Case cboEncodeType.Text
    '                Case "Standard 2 of 5"
    '                    T = BarcodeLib.TYPE.Standard2of5
    '                Case "Code 39"
    '                    T = BarcodeLib.TYPE.CODE39
    '                Case "Code 39 Extended"
    '                    T = BarcodeLib.TYPE.CODE39Extended
    '                Case "Code 93"
    '                    T = BarcodeLib.TYPE.CODE93
    '                Case "UPC-A"
    '                    T = BarcodeLib.TYPE.UPCA
    '                Case "UPC-E"
    '                    T = BarcodeLib.TYPE.UPCE
    '                Case "UPC 2 Digit Ext."
    '                    T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_2DIGIT
    '                Case "EAN-13"
    '                    T = BarcodeLib.TYPE.EAN13
    '                Case "UPC 5 Digit Ext."
    '                    T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_5DIGIT
    '                Case "JAN-13"
    '                    T = BarcodeLib.TYPE.JAN13
    '                Case "PostNet"
    '                    T = BarcodeLib.TYPE.PostNet
    '                Case "Codabar"
    '                    T = BarcodeLib.TYPE.Codabar
    '                Case "Bookland/ISBN"
    '                    T = BarcodeLib.TYPE.BOOKLAND
    '                Case "Interleaved 2 of 5"
    '                    T = BarcodeLib.TYPE.Interleaved2of5
    '                Case "ITF-14"
    '                    T = BarcodeLib.TYPE.ITF14
    '                Case "EAN-8"
    '                    T = BarcodeLib.TYPE.EAN8
    '                Case "Code11"
    '                    T = BarcodeLib.TYPE.CODE11
    '                Case "Code128"
    '                    T = BarcodeLib.TYPE.CODE128
    '                Case "Code128 - A"
    '                    T = BarcodeLib.TYPE.CODE128A
    '                Case "Code128 - b"
    '                    T = BarcodeLib.TYPE.CODE128B
    '                Case "Code128 - C"
    '                    T = BarcodeLib.TYPE.CODE128C
    '                Case "LOGMARS"
    '                    T = BarcodeLib.TYPE.LOGMARS
    '                Case "MSI"
    '                    T = BarcodeLib.TYPE.MSI_Mod10
    '                Case "Telepen"
    '                    T = BarcodeLib.TYPE.TELEPEN
    '                Case "FIM"
    '                    T = BarcodeLib.TYPE.FIM
    '            End Select

    '            b.IncludeLabel = True ' chkGenerateLabel.Checked
    '            ' PicBarcode.
    '            PicBarcode.Image = b.Encode(T, StrArray(AIndex), 100, 30)
    '            dtReport.Rows(dtReport.Rows.Count - 1)(Column) = ImageToByte(PicBarcode.Image)
    '            dtReport.Rows(dtReport.Rows.Count - 1)(Column2) = StrName(AIndex)     'Insert Other Value
    '            Column = Column + 1
    '            Column2 = Column2 + 1
    '            If Column = 9 Then
    '                If StrArray.Length <> ArrCount Then
    '                    dtReport.Rows.Add()
    '                    Column = 0
    '                    Column2 = 9
    '                End If
    '            End If
    '            AIndex = AIndex + 1

    '        Next


    '        dgvDetail.DataSource = dtReport
    '        dgvDetail.Columns("No 10").Visible = True
    '        dgvDetail.Columns("No 11").Visible = True
    '        dgvDetail.Columns("No 12").Visible = True
    '        dgvDetail.Columns("No 13").Visible = True
    '        dgvDetail.Columns("No 14").Visible = True
    '        dgvDetail.Columns("No 15").Visible = True
    '        dgvDetail.Columns("No 16").Visible = True
    '        dgvDetail.Columns("No 17").Visible = True
    '        dgvDetail.Columns("No 18").Visible = True
    '        dgvDetail.RowTemplate.Height = 30 + 20
    '        dgvDetail.Columns("No 1").Width = 100 + 20
    '        dgvDetail.Columns("No 2").Width = 100 + 20
    '        dgvDetail.Columns("No 3").Width = 100 + 20
    '        dgvDetail.Columns("No 4").Width = 100 + 20
    '        dgvDetail.Columns("No 5").Width = 100 + 20
    '        dgvDetail.Columns("No 6").Width = 100 + 20
    '        dgvDetail.Columns("No 7").Width = 100 + 20
    '        dgvDetail.Columns("No 8").Width = 100 + 20
    '        dgvDetail.Columns("No 9").Width = 100 + 20

    '        If ((StrArray.Length Mod 9) = 0) Then
    '            dgvDetail.Rows.RemoveAt(dgvDetail.Rows.Count - 1)

    '        End If


    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message & ", (Click Print Button to Print Barcode)!!!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    End Try
    'End Sub

    Public Function ImageToByte(ByVal img As Image) As Byte()
        Dim imgStream As MemoryStream = New MemoryStream()
        img.Save(imgStream, System.Drawing.Imaging.ImageFormat.Png)
        imgStream.Close()
        Dim byteArray As Byte() = imgStream.ToArray()
        imgStream.Dispose()
        Return byteArray
    End Function

#End Region

    Private Sub cboEncodeType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboEncodeType.SelectedIndexChanged
        Select Case cboEncodeType.Text

            Case "Code 39"
                T = BarcodeLib.TYPE.CODE39
            Case "Code 39 Extended"
                T = BarcodeLib.TYPE.CODE39Extended
            Case "Code 93"
                T = BarcodeLib.TYPE.CODE93
            Case "JAN-13"
                T = BarcodeLib.TYPE.JAN13
            Case "PostNet"
                T = BarcodeLib.TYPE.PostNet
            Case "Codabar"
                T = BarcodeLib.TYPE.Codabar
            Case "Bookland/ISBN"
                T = BarcodeLib.TYPE.BOOKLAND
            Case "Interleaved 2 of 5"
                T = BarcodeLib.TYPE.Interleaved2of5
            Case "ITF-14"
                T = BarcodeLib.TYPE.ITF14
            Case "EAN-8"
                T = BarcodeLib.TYPE.EAN8
            Case "Code11"
                T = BarcodeLib.TYPE.CODE11
            Case "Code128"
                T = BarcodeLib.TYPE.CODE128
            Case "Code128 - A"
                T = BarcodeLib.TYPE.CODE128A
            Case "Code128 - b"
                T = BarcodeLib.TYPE.CODE128B
            Case "Code128 - C"
                T = BarcodeLib.TYPE.CODE128C
            Case "LOGMARS"
                T = BarcodeLib.TYPE.LOGMARS
            Case "MSI"
                T = BarcodeLib.TYPE.MSI_Mod10
            Case "Telepen"
                T = BarcodeLib.TYPE.TELEPEN
            Case "FIM"
                T = BarcodeLib.TYPE.FIM
        End Select
    End Sub
    Private Sub ToPrintBouchar(ByVal rowc As Integer)
        Dim a As New PaperSize("A4 (210 x 148 mm)", 827, 1169) '827 299
        a.Width = 827
        a.Height = 1169
        Dim ps As New PageSettings
        ps.PaperSize = a
        ps.Landscape = False
        ps.Margins.Top = 0
        ps.Margins.Bottom = 0
        ps.Margins.Left = 0
        ps.Margins.Right = 0
        PrintDocument1.DefaultPageSettings = ps

        StatusA5 = False
        rowc = DataGridView1.RowCount - 2
        Dim lop As Integer = 1
        If rowc > (70) Then
            lop = (rowc \ (70))
            If rowc Mod (70) <> 0 Then
                lop = lop + 1
            End If
        End If
        StatusA5Pn = 0
        For i As Integer = 0 To lop - 1
            If i = lop - 1 Then StatusA5 = True
            StatusA5Pn = i * (70)
            '      For j As Integer = 1 To num
            '   If Prw = True Then
            PrintPreviewDialog1.Document = PrintDocument1
            PrintPreviewDialog1.WindowState = FormWindowState.Maximized
            PrintPreviewDialog1.ShowDialog()
            'Else
            '    pdoc.Print()
            'End If
            'Next
        Next

        'Me.PrintPreviewDialog1.Document = Me.PrintDocument1
        'Me.PrintPreviewDialog1.WindowState = FormWindowState.Maximized
        'Me.PrintPreviewDialog1.ShowDialog()
    End Sub
    Private Function GetRoc() As Integer
        Dim Total As Integer = 0
        If dgvHeader.Rows.Count > 1 Then

            For Row As Integer = 0 To dgvHeader.RowCount - 1
                Total += dgvHeader.Rows(Row).Cells("Qty").Value
            Next
            '       Me.Fun_CreateDataTable(Total - 1)
        End If
        Return ((Total - 1) / 5) + 1
    End Function
#Region "A4"
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim CountLabel As Integer = 0
        Dim Xx As Double = 0
        Dim Yy As Double = 15 - 3

        Dim Count As Integer
        If StatusA5 = True Then
            Count = DataGridView1.RowCount '- 1
        Else
            Count = StatusA5Pn + (71)
        End If

        '     Total = Total - 1
        Dim StrArray(Count - 2) As String
        Dim StrName(Count - 2) As String
        Dim StrItem(Count - 2) As String
        '   Dim Count As Integer = DataGridView1.RowCount
        Dim RowIndex As Integer = 0
        For i As Integer = 1 + StatusA5Pn To Count - 1
            'For I As Integer = 0 To Count - 2
            If DataGridView1.Rows(i - 1).Cells(1).Value.ToString <> Nothing And DataGridView1.Rows(i - 1).Cells(1).Value <> 0 Then
                '    For J As Integer = 0 To dgvHeader.Rows(I).Cells("Qty").Value - 1
                StrArray(RowIndex) = DataGridView1.Rows(i - 1).Cells(0).Value.ToString()
                If (DataGridView1.Rows(i - 1).Cells(2).Value.ToString <> "") Then
                    StrName(RowIndex) = DataGridView1.Rows(i - 1).Cells(2).Value.ToString()
                    StrItem(RowIndex) = DataGridView1.Rows(i - 1).Cells(3).Value.ToString()
                Else
                    StrName(RowIndex) = ""
                    StrItem(RowIndex) = ""
                End If
                RowIndex += 1
                '    Next
            End If
        Next
        Dim AIndex As Integer = 0
        Dim EncodeValue As String = ""
        For ArrCount As Integer = 0 To Count - 2 'StrArray.Length - 1
            If StrArray(AIndex) <> Nothing Then
                Select Case cboEncodeType.Text
                    Case "Standard 2 of 5"
                        T = BarcodeLib.TYPE.Standard2of5
                    Case "Code 39"
                        T = BarcodeLib.TYPE.CODE39
                    Case "Code 39 Extended"
                        T = BarcodeLib.TYPE.CODE39Extended
                    Case "Code 93"
                        T = BarcodeLib.TYPE.CODE93
                    Case "UPC-A"
                        T = BarcodeLib.TYPE.UPCA
                    Case "UPC-E"
                        T = BarcodeLib.TYPE.UPCE
                    Case "UPC 2 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_2DIGIT
                    Case "EAN-13"
                        T = BarcodeLib.TYPE.EAN13
                    Case "UPC 5 Digit Ext."
                        T = BarcodeLib.TYPE.UPC_SUPPLEMENTAL_5DIGIT
                    Case "JAN-13"
                        T = BarcodeLib.TYPE.JAN13
                    Case "PostNet"
                        T = BarcodeLib.TYPE.PostNet
                    Case "Codabar"
                        T = BarcodeLib.TYPE.Codabar
                    Case "Bookland/ISBN"
                        T = BarcodeLib.TYPE.BOOKLAND
                    Case "Interleaved 2 of 5"
                        T = BarcodeLib.TYPE.Interleaved2of5
                    Case "ITF-14"
                        T = BarcodeLib.TYPE.ITF14
                    Case "EAN-8"
                        T = BarcodeLib.TYPE.EAN8
                    Case "Code11"
                        T = BarcodeLib.TYPE.CODE11
                    Case "Code128"
                        T = BarcodeLib.TYPE.CODE128
                    Case "Code128 - A"
                        T = BarcodeLib.TYPE.CODE128A
                    Case "Code128 - b"
                        T = BarcodeLib.TYPE.CODE128B
                    Case "Code128 - C"
                        T = BarcodeLib.TYPE.CODE128C
                    Case "LOGMARS"
                        T = BarcodeLib.TYPE.LOGMARS
                    Case "MSI"
                        T = BarcodeLib.TYPE.MSI_Mod10
                    Case "Telepen"
                        T = BarcodeLib.TYPE.TELEPEN
                    Case "FIM"
                        T = BarcodeLib.TYPE.FIM
                End Select
                b.IncludeLabel = False
                PicBarcode.Image = b.Encode(T, StrArray(AIndex), 153, 15) '30
                If (CountLabel Mod 5) = 0 Then
                    Xx = 15
                    If CountLabel >= 5 Then Yy = Yy + 75 + 8
                Else
                    If CountLabel = 0 Then
                        Xx = 15
                    Else
                        Xx = Xx + 153 + 9
                    End If
                End If
                '= New Font("Pyidaungsu", 8, FontStyle.Bold)
                e.Graphics.DrawString("Price: " & StrName(AIndex), New Font("Pyidaungsu", 9, FontStyle.Bold), Brushes.Black, Xx - 15 + JfyPtr, Yy - 15) 'StrArray
                e.Graphics.DrawString(StrItem(AIndex), New Font("Pyidaungsu", 9, FontStyle.Regular), Brushes.Black, Xx - 15 + JfyPtr, Yy - 3)
                e.Graphics.DrawString(StrArray(AIndex), New Font("Pyidaungsu", 9, FontStyle.Bold), Brushes.Black, Xx - 15 + JfyPtr, Yy + 26)
                CountLabel = CountLabel + 1
                Dim Ximg As Integer = (PicBarcode.Image.Width / 2) + CInt(Xx)
                e.Graphics.DrawImage(PicBarcode.Image, (CInt(Xx + JfyPtr) - 25), CInt(Yy) + 15) '+ 15)
                AIndex = AIndex + 1
            End If
        Next
    End Sub
#End Region
    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        JfyPtr = ChangeNumber(txtCry.Text)
        Config_JustifyPrinter = JfyPtr
        'FrmAppControl.DB_Update("JustifyPrinter", JfyPtr)
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")
        IniFileConfig.SetKeyValue("CONFIG", "JustifyPrinter", Config_JustifyPrinter)
        IniFileConfig.Save(Application.StartupPath & "\Config.ini")
        MsgBox("Update Complete")
    End Sub

    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                'SELECT TOP (200) AID, Barcode, StockName, Catg, Qty, SPrice1, SPrice2, Reorder, Store, rKey, SPrice3, SPrice4, DSP1, DSP2, DSP3, DSP4, UName, FSPrice1, FSPrice2, FSPrice3, FSPrice4, CrStd, D1, D2, D3, D4, PkSale1, PkSale2, PkSale3, PkSale4, 
                '     From TblStock
                Dim sql As String = "SELECT StockName,SPrice1,Qty FROM TblStock WHERE Barcode = N'" & txtBarcode.Text & "'" ' and Station = N'" & CboStation.Text & "'"
                Dim da As SqlDataAdapter
                Dim ds As New DataSet
                da = New SqlDataAdapter(sql, conn)
                da.Fill(ds, "E")
                If ds.Tables("E").Rows().Count > 0 Then
                    txtName.Text = ds.Tables("E").Rows(0).Item("StockName").ToString
                    txtQty.Text = ds.Tables("E").Rows(0).Item("Qty").ToString
                    txtPrice.Text = ds.Tables("E").Rows(0).Item("SPrice1").ToString
                Else
                    txtName.Text = ""
                    txtQty.Text = ""
                    txtPrice.Text = ""
                    txtBarcode.Text = ""
                End If
        End Select
    End Sub
    Private Sub ADD_DGV()
        Dim j As Integer = dgvHeader.RowCount - 1
        dgvHeader.Rows.Add()
        dgvHeader.Rows(j).Cells(0).Value = txtBarcode.Text
        dgvHeader.Rows(j).Cells(1).Value = ChangeNumber(txtQty.Text)
        dgvHeader.Rows(j).Cells(2).Value = txtPrice.Text
        dgvHeader.Rows(j).Cells(3).Value = txtName.Text
    End Sub

    Private Sub ADD_DGV_Qty(ByVal Qt As Integer, ByVal BCode As String, ByVal Prc As String, ByVal BName As String)
        Dim j As Integer = DataGridView1.RowCount - 1
        For i As Integer = 1 To Qt '- 1
            DataGridView1.Rows.Add()
            DataGridView1.Rows(j).Cells(0).Value = BCode ' txtBarcode.Text
            DataGridView1.Rows(j).Cells(1).Value = 1 ' ChangeNumber(txtQty.Text)
            DataGridView1.Rows(j).Cells(2).Value = Prc ' txtPrice.Text
            DataGridView1.Rows(j).Cells(3).Value = BName ' txtName.Text
            j += 1
        Next
    End Sub

    Private Sub txtPrice_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPrice.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If ChangeNumber(txtQty.Text) > 0 Then
                    ADD_DGV()
                    txtName.Text = ""
                    txtQty.Text = ""
                    txtPrice.Text = ""
                    txtBarcode.Text = ""
                    txtBarcode.Focus()
                Else
                    MsgBox("Fill Qty!")
                End If
        End Select
    End Sub
End Class