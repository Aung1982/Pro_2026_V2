Imports System.Drawing
Imports System.Drawing.Printing

Public Class FrmVoucherPrint

    Private PrtDGV As DataGridView
    Private FooterList As List(Of Tuple(Of String, String, Boolean))
    Private CurrentRow As Integer = 0

    ' Fonts
    Private FtHead As New Font("Pyidaungsu", 14, FontStyle.Bold)
    Private Ft9 As New Font("Pyidaungsu", 9)
    Private Ft10 As New Font("Pyidaungsu", 10)
    Private Ft10b As New Font("Pyidaungsu", 10, FontStyle.Bold)

    Private Sub FrmVoucherPrint_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub
    Private Sub p()
        ' Test DataGridView setup
        PrtDGV = New DataGridView()
        PrtDGV.Columns.Add("No", "No")
        PrtDGV.Columns.Add("Item", "ပစ္စည်းအမည်")
        PrtDGV.Columns.Add("Unit", "အမျိုးအစား")
        PrtDGV.Columns.Add("Qty", "အရေအတွက်")
        PrtDGV.Columns.Add("Price", "တန်ဖိုး")
        PrtDGV.Columns.Add("Total", "စုစုပေါင်း")

        For i As Integer = 1 To 13
            PrtDGV.Rows.Add(i, "portrait (A5 height > width) သုံးနေတာလား ပြောပါ — " & i.ToString(), "ကတ် ငွေ", "12,500", "1,000", "50,000")
        Next

        ' Footer Items (Dynamic)
        FooterList = New List(Of Tuple(Of String, String, Boolean))()
        FooterList.Add(Tuple.Create("စုစုပေါင်း", "50,000", False))
        FooterList.Add(Tuple.Create("လျော့ငွေ", "5,000", False))
        'FooterList.Add(Tuple.Create("အခွန်", "0", False))
        'FooterList.Add(Tuple.Create("FOC", "0", False))
        FooterList.Add(Tuple.Create("သင့်ငွေ", "60,000", True))
        FooterList.Add(Tuple.Create("ပေးငွေ", "60,000", False))
        FooterList.Add(Tuple.Create("အကြွေးငွေ", "40,000", False))

        PrintPreview()
    End Sub

    Private Sub PrintPreview()


        Dim pd As New PrintPreviewDialog
            Dim pdoc As New PrintDocument
            'If x_VrInDis = 0 Then
            '    PrClPrint(220, Ft10)
            AddHandler pdoc.PrintPage, AddressOf PrintPage_A5
            'Else
            '    PrClPrint(195, Ft10)
            '    AddHandler pdoc.PrintPage, AddressOf A5_SimDis
            'End If
            Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 584, 827)
            a.Width = 827
            a.Height = 827
            Dim ps As New PageSettings
            ps.PaperSize = a
            ps.Margins.Top = 10
            ps.Margins.Bottom = 10
            ps.Margins.Left = 121.5 + 10
            ps.Margins.Right = 121.5 + 10
        'pdoc.DefaultPageSettings = ps
        'pdoc.PrinterSettings.PrinterName = PName
        'StatusA5 = False
        'Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
        '    Dim UndLine As Integer = 1
        '    'UdLine6 = 0
        '    Dim lop As Integer = GetNumPage(rowcz, 19, 0)

        'For i As Integer = 0 To lop - 1
        '        If i = lop - 1 Then StatusA5 = True
        '        StatusA5Pn = i * 19
        '        For j As Integer = 1 To num
        '            If Prw = True Then
        '                pd.Document = pdoc
        '                pd.WindowState = FormWindowState.Maximized
        '                pd.ShowDialog()
        '            Else
        '                pdoc.Print()
        '            End If
        '        Next
        '    Next

        'New
        'Dim pd As New PrintDocument()
        'Dim ps As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 827, 827) '584, 827)
        ''Dim ps As New PaperSize("A5_300dpi", 1748, 2480) ' 148*11.81, 210*11.81 pixels at 300DPI
        'ps.RawKind = PaperKind.Custom

        'With pdoc.DefaultPageSettings
        '    .PaperSize = ps
        '    .Landscape = False
        '    .Margins = New Margins(0, 0, 0, 0)
        'End With

        'AddHandler pd.PrintPage, AddressOf PrintPage_A5
        Dim pp As New PrintPreviewDialog With {.Document = pdoc}
        pp.Width = 827
        pp.Height = 827
        pp.ShowDialog()

    End Sub

    Private Sub PrintPage_A5(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        ' Margins (pixels)
        Dim leftX As Integer = 50
        Dim topY As Integer = 60
        Dim pageWidth As Integer = 720
        Dim pageHeight As Integer = 780
        Dim y As Integer = topY

        ' Fonts
        Dim FtHead As New Font("Pyidaungsu", 13, FontStyle.Bold)
        Dim Ft10 As New Font("Pyidaungsu", 10)
        Dim Ft10b As New Font("Pyidaungsu", 10, FontStyle.Bold)
        Dim Ft9 As New Font("Pyidaungsu", 9)
        Dim fmtRight As New StringFormat With {.Alignment = StringAlignment.Far}
        Dim fmtLeft As New StringFormat With {.Alignment = StringAlignment.Near}

        ' Thin border pens
        Dim thinPen As New Pen(Color.Black, 0.8F)
        Dim gridPen As New Pen(Color.Gray, 0.5F)

        '---------------- HEADER ----------------
        g.DrawString("my Pro", FtHead, Brushes.Black, leftX + 280, y)
        y += 25
        g.DrawString("Phone", Ft10, Brushes.Black, leftX + 310, y)
        y += 25
        g.DrawLine(thinPen, leftX, y, leftX + pageWidth, y)
        y += 15
        g.DrawString("အမည် : U Aung Aung", Ft10, Brushes.Black, leftX, y)
        g.DrawString("Ph. 09966668888", Ft10, Brushes.Black, leftX + 220, y)
        g.DrawString("ဘောင်ချာနံပါတ် : No.1", Ft10, Brushes.Black, leftX + 500, y)
        y += 25
        g.DrawString("လိပ်စာ : Pyin Oo Lwin", Ft10, Brushes.Black, leftX, y)
        g.DrawString("ရက်စွဲ : " & Now.ToString("yyyy-MM-dd HH:mm:ss"), Ft10, Brushes.Black, leftX + 400, y)
        y += 30

        '---------------- TABLE HEADER ----------------
        Dim col1 = leftX + 5
        Dim col2 = leftX + 40
        Dim col3 = leftX + 300
        Dim col4 = leftX + 420
        Dim col5 = leftX + 520
        Dim col6 = leftX + 620

        g.FillRectangle(Brushes.LightGray, leftX, y, pageWidth, 25)
        g.DrawRectangle(thinPen, leftX, y, pageWidth, 25)
        g.DrawString("စဉ်", Ft10b, Brushes.Black, col1, y + 5)
        g.DrawString("ပစ္စည်းအမည်", Ft10b, Brushes.Black, col2, y + 5)
        g.DrawString("အမျိုးအစား", Ft10b, Brushes.Black, col3, y + 5)
        g.DrawString("အရေအတွက်", Ft10b, Brushes.Black, col4, y + 5)
        g.DrawString("တန်ဖိုး", Ft10b, Brushes.Black, col5, y + 5)
        g.DrawString("စုစုပေါင်း", Ft10b, Brushes.Black, col6, y + 5)
        y += 25

        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim rowHeight As Integer = 25
        Dim availableHeight As Integer = pageHeight - 150

        While i < PrtDGV.RowCount
            Dim row = PrtDGV.Rows(i)
            Dim itemText As String = SafeStr(row.Cells(1).Value)

            ' Measure wrapped height
            Dim layoutWidth As Single = 250
            Dim measured As SizeF = g.MeasureString(itemText, Ft10, CInt(layoutWidth))
            Dim neededH As Integer = Math.Max(rowHeight, CInt(measured.Height + 8))

            ' Check for next page
            If y + neededH > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                Return
            End If

            g.DrawRectangle(gridPen, leftX, y, pageWidth, neededH)
            g.DrawString(SafeStr(row.Cells(0).Value), Ft10, Brushes.Black, col1, y + 5)
            Dim itemRect As New RectangleF(col2, y + 4, layoutWidth, neededH - 8)
            g.DrawString(itemText, Ft10, Brushes.Black, itemRect, fmtLeft)
            g.DrawString(SafeStr(row.Cells(2).Value), Ft10, Brushes.Black, col3, y + 5)
            g.DrawString(SafeStr(row.Cells(3).Value), Ft10, Brushes.Black, col4, y + 5)
            g.DrawString(SafeStr(row.Cells(4).Value), Ft10, Brushes.Black, col5, y + 5)
            g.DrawString(SafeStr(row.Cells(5).Value), Ft10, Brushes.Black, col6 + 40, y + 5, fmtRight)

            y += neededH
            i += 1
        End While

        CurrentRow = i

        '---------------- FOOTER ----------------
        y += 10
        g.DrawLine(thinPen, leftX, y, leftX + pageWidth, y)
        y += 10
        Dim fy = y
        For Each f In FooterList
            Dim fnt As Font = If(f.Item3, Ft10b, Ft10)
            g.DrawString(f.Item1 & " :", fnt, Brushes.Black, leftX + 480, fy)
            g.DrawString(f.Item2, fnt, Brushes.Black, leftX + 700, fy, fmtRight)
            fy += 25
        Next
        fy += 10
        g.DrawString("Authorized by__________    Received by__________", Ft9, Brushes.Black, leftX + 80, fy)
        fy += 25
        g.DrawString("End Page", Ft9, Brushes.Black, leftX, fy)

        e.HasMorePages = False
        CurrentRow = 0
    End Sub
    Private Function SafeStr(v As Object) As String
        If v Is Nothing OrElse v Is DBNull.Value Then
            Return ""
        End If
        Return v.ToString()
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        p()
    End Sub
End Class
