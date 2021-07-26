Imports System.Drawing.Printing
Imports System.IO

Module Mdu_Print
    'Public VrLineNum As Integer
    Dim A5Line As Integer = 16
    Dim A4Line As Integer = 27
    'Public A4VrLineNum As Integer
    'Public ShopDetail() As String
    Dim StatusA5 As Boolean
    Dim StatusA5Pn As Integer
    Public Ft8i As Font = New Font("Pyidaungsu", 8, FontStyle.Italic)

    Public Ft8 As Font = New Font("Pyidaungsu", 8, FontStyle.Regular)
    Public Ft8b As Font = New Font("Pyidaungsu", 8, FontStyle.Bold)

    Public Ft9 As Font = New Font("Pyidaungsu", 9, FontStyle.Regular)
    Public Ft9b As Font = New Font("Pyidaungsu", 9, FontStyle.Bold)

    Public Ft10 As Font = New Font("Pyidaungsu", 10, FontStyle.Regular)
    Public Ft10b As Font = New Font("Pyidaungsu", 10, FontStyle.Bold)

    Public Ft11 As Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
    Public Ft11b As Font = New Font("Pyidaungsu", 11, FontStyle.Bold)

    Public Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12b As Font = New Font("Pyidaungsu", 12, FontStyle.Bold)

    Public Ft13 As Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
    Public Ft13b As Font = New Font("Pyidaungsu", 13, FontStyle.Bold)

    Public Ft14 As Font = New Font("Pyidaungsu", 14, FontStyle.Regular)
    Public Ft14b As Font = New Font("Pyidaungsu", 14, FontStyle.Bold)

    Public Ft15 As Font = New Font("Pyidaungsu", 15, FontStyle.Regular)
    Public Ft15b As Font = New Font("Pyidaungsu", 15, FontStyle.Bold)

    Public Ft16 As Font = New Font("Pyidaungsu", 16, FontStyle.Regular)
    Public Ft16b As Font = New Font("Pyidaungsu", 16, FontStyle.Bold)

    Public Ft17 As Font = New Font("Pyidaungsu", 17, FontStyle.Regular)
    Public Ft17b As Font = New Font("Pyidaungsu", 17, FontStyle.Bold)

    'Dim Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12_I As Font = New Font("Pyidaungsu", 12, FontStyle.Italic)

    Dim P_lbl_1 As String
    Dim P_lbl_2 As String
    Dim P_lbl_3 As String
    Dim P_lbl_4 As String
    Dim P_lbl_5 As String
    Dim P_lbl_6 As String
    Dim P_lbl_7 As String
    Dim P_lbl_8 As String
    Dim P_lbl_9 As String

    Dim P_Dta_1 As String
    Dim P_Dta_2 As String
    Dim P_Dta_3 As String
    Dim P_Dta_4 As String
    Dim P_Dta_5 As String
    Dim P_Dta_6 As String
    Dim P_Dta_7 As String
    Dim P_Dta_8 As String
    Dim P_Dta_9 As String

    Dim C_Name As String
    Dim C_Address As String
    Dim C_Ph As String
    Dim V_VrNo As String
    Dim V_DTime As String
    Dim V_Prv_Amt As String
    Dim V_Chashier As String
    Dim P_Dta_Qty As String = ""
    Public Prt_Vr_DGV As DataGridView
    Public Prt_Vr_DGV_2 As DataGridView
    ReadOnly Fr_Ft As String = " "

    Public Paper_Kind As PaperKind = PaperKind.A4
    Public Paper_Lansc As Boolean = False
    Public Paper_Left As Integer = 100
    Public Paper_Right As Integer = 100
    Public Paper_Top As Integer = 100
    Public Paper_Bottom As Integer = 100
    Public AlignBoday() As Integer
    Public DfA4A5_img As Image
    Public DfSlip3_img As Image
    Public std_DfA4A5 As Boolean
    Public std_DfSlip3 As Boolean

    'Public Config_PrinterName As String = ""
    Public Sub CreateDGV(ByVal Clumn As Integer)
        Dim TDGV As New DataGridView
        TDGV.ColumnCount = Clumn
        For cc As Integer = 0 To Clumn - 1
            TDGV.Columns(cc).Name = "Column" & cc.ToString
        Next
        Prt_Vr_DGV = TDGV
    End Sub
    Public Sub CreateDGV_2(ByVal Clumn As Integer)
        Dim TDGV As New DataGridView
        TDGV.ColumnCount = Clumn
        For cc As Integer = 0 To Clumn - 1
            TDGV.Columns(cc).Name = "Column" & cc.ToString
        Next
        Prt_Vr_DGV_2 = TDGV
    End Sub
    Public Sub Global_Print(ByVal Ar_lbl() As String, ByVal Ar_Dta() As String, ByVal Ar_Vr() As String, ByVal Num_ As Integer, ByVal Prv_ As Boolean, ByVal P_Name As String, ByVal P_Size As String, ByVal Cur_Name As String)
        P_lbl_1 = Ar_lbl(0)
        P_lbl_2 = Ar_lbl(1)
        P_lbl_3 = Ar_lbl(2)
        P_lbl_4 = Ar_lbl(3)
        P_lbl_5 = Ar_lbl(4)
        P_lbl_6 = Ar_lbl(5)
        P_lbl_7 = Ar_lbl(6)
        P_lbl_8 = Ar_lbl(7)
        P_lbl_9 = Ar_lbl(8)

        P_Dta_1 = Ar_Dta(0)
        P_Dta_2 = Ar_Dta(1)
        P_Dta_3 = Ar_Dta(2)
        P_Dta_4 = Ar_Dta(3)
        P_Dta_5 = Ar_Dta(4)
        P_Dta_6 = Ar_Dta(5)
        P_Dta_7 = Ar_Dta(6)
        P_Dta_8 = Ar_Dta(7)
        P_Dta_9 = Ar_Dta(8)

        C_Name = Cur_Name ' Ar_Vr(0)
        C_Address = Ar_Vr(1)
        C_Ph = Ar_Vr(2)
        V_VrNo = Ar_Vr(3)
        V_DTime = Ar_Vr(4)
        V_Chashier = Ar_Vr(5)
        P_Dta_Qty = Ar_Vr(6)

        'Prt_Vr_DGV_2.Rows.Clear()
        If Prt_Vr_DGV_2.RowCount > 1 Then
            ToPrintBouchar(Num_, Prv_, P_Name, P_Size)
        End If
    End Sub
    Private Sub ToPrintBouchar(ByVal num As Integer, ByVal Prw As Boolean, ByVal PName As String, ByVal PSize As String)
        Try
            Select Case PSize
                Case "A4"
                    PrClPrint(380, Ft11)
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf A14Print
                    Dim a As New System.Drawing.Printing.PaperSize("A4 (210 x 148 mm)", 827, 1169)
                    a.Width = 827
                    a.Height = 1169
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 10
                    ps.Margins.Right = 10

                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                    StatusA5 = False

                    Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                    Dim lop As Integer = GetNumPage(rowcz, A4Line, 4)

                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * A4Line
                        For j As Integer = 1 To num
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next

                Case "A5"
                    PrClPrint(240, Ft10)
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf A5Print
                    Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 584, 827)
                    a.Width = 827
                    a.Height = 827
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 121.5 + 10
                    ps.Margins.Right = 121.5 + 10
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                    StatusA5 = False

                    Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                    Dim lop As Integer = GetNumPage(rowcz, A5Line, 4)

                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * A5Line
                        For j As Integer = 1 To num
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next

                Case "Slip", "3 in Slip"
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf Inc3Print
                    Dim rw As Integer = 1450 + (25 * Prt_Vr_DGV_2.RowCount - 1)
                    Dim a As New System.Drawing.Printing.PaperSize("Slip (78 x ... mm)", rw, 293)
                    a.Width = 293
                    a.Height = rw
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName 'PrinterName
                    For i As Integer = 1 To num
                        If Prw = True Then
                            pd.Document = pdoc
                            pd.WindowState = FormWindowState.Maximized
                            pd.ShowDialog()
                        Else
                            pdoc.Print()
                        End If
                    Next

            End Select


            'End If
        Catch ex As Exception
            MsgBox("Error:: " & ex.Message)
        End Try
    End Sub
    Public Function GetNumPage(ByVal CurLine As Integer, ByVal LimitLine As Integer, ByVal UnderLine As Integer) As Integer
        Dim RtnLine As Integer
        Dim GLine As Integer = GetOnlyInt(CurLine / LimitLine)
        Dim ModGline As Integer = CurLine Mod LimitLine
        Dim ExLime As Integer = GetOnlyInt((ModGline + UnderLine) / LimitLine)
        Dim ModExLine As Integer = (ModGline + UnderLine) Mod LimitLine '(((ModGline + UnderLine) Mod LimitLine) + UnderLine) Mod LimitLine
        If ModExLine > 0 Then
            RtnLine = GLine + ExLime + 1
        Else
            RtnLine = GLine + ExLime
        End If
        Return RtnLine
    End Function
    Private Sub PrClPrint(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font) ', ByVal VrSizeInt As Integer, ByVal StrFont As Font) As Integer
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                PreCalStrWidth(.Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value)
            End With
        Next
    End Sub
    Public Function PreCalStrWidth(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String) As Integer
        'Dim ee As New System.Drawing.Printing.PrintPageEventArgs
        'Dim Lk As System.Drawing.SizeF = measurestr
        'Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(Str, stringFont)
        'stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            'stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = Str
        Else
            PrtStr = strNew
        End If
        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        If PlusYx = 0 Then
            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
        Else
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
        End If
        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function

    Private Sub A14Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 20
        Dim yy As Integer = 40 + 50 + 20

        MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990, 20, New Font("Zawgyi-One", 25, FontStyle.Bold))
        MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990, 80, New Font("Zawgyi-One", 16, FontStyle.Bold))
        MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990, 115, New Font("Zawgyi-One", 14, FontStyle.Bold))
        MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990, 150, New Font("Zawgyi-One", 11, FontStyle.Bold))

        e.Graphics.DrawString("Name", Ft11, Brushes.Black, 25, 185)
        e.Graphics.DrawString("Vr. No.", Ft11, Brushes.Black, 225, 185)
        e.Graphics.DrawString("Date", Ft11, Brushes.Black, 540, 185)

        e.Graphics.DrawString("Address", Ft11, Brushes.Black, 25, 210)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 580, 180)

        e.Graphics.DrawLine(Pens.Black, 85, 200, 220, 200)
        e.Graphics.DrawLine(Pens.Black, 280, 200, 525, 200)

        e.Graphics.DrawLine(Pens.Black, 580, 200, 805 - Xx, 200)
        e.Graphics.DrawLine(Pens.Black, 85, 225, 805 - Xx, 225)

        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 280, 180)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85, 180)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85, 205)

        e.Graphics.DrawLine(Pens.Black, 25, 235, 805 - Xx, 235)
        e.Graphics.DrawLine(Pens.Black, 25, 285, 805 - Xx, 285)

        e.Graphics.DrawLine(Pens.Black, 580, 235, 580, 980 - yy)
        e.Graphics.DrawLine(Pens.Black, 700 - Xx, 235, 700 - Xx, 1140 - yy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx, 235, 805 - Xx, 1140 - yy)

        e.Graphics.DrawString("NO", Ft11b, Brushes.Black, 35, 245)
        e.Graphics.DrawString("DESCRIPTION", Ft11b, Brushes.Black, 245, 245)
        e.Graphics.DrawString("QUANTITY", Ft11b, Brushes.Black, 485, 245)
        e.Graphics.DrawString("PRICE", Ft11b, Brushes.Black, 625 - Xx, 245)
        e.Graphics.DrawString("TOTAL", Ft11b, Brushes.Black, 725 - Xx, 245)

        Dim DCount As Integer
        If StatusA5 = True Then
            e.Graphics.DrawLine(Pens.Black, 25, 980 - yy, 805 - Xx, 980 - yy)

            e.Graphics.DrawLine(Pens.Black, 25, 235, 25, 980 - yy)
            e.Graphics.DrawLine(Pens.Black, 70, 235, 70, 980 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 235, 480, 1140 - yy)

            e.Graphics.DrawLine(Pens.Black, 480, 1020 - yy, 805 - Xx, 1020 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1060 - yy, 805 - Xx, 1060 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1100 - yy, 805 - Xx, 1100 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 1140 - yy, 805 - Xx, 1140 - yy)

            'e.Graphics.DrawLine(Pens.Black, 701 - Xx, 980 - yy, 701 - Xx, 1140 - yy)

            '  e.Graphics.DrawLine(Pens.Black, 375, 980 - yy, 375, 1140 - yy)
            'e.Graphics.DrawLine(Pens.Black, 481, 980 - yy, 481, 1140 - yy)
            'e.Graphics.DrawLine(Pens.Black, 480, 980 - yy, 480, 1140 - yy)

            e.Graphics.DrawString("Casher:" & V_Chashier & Fr_Ft, Ft11b, Brushes.Black, 25, 985 - yy)
            'Dim Lsler As String = "ေရာင္းသူ၊_________________ လက္ခံသူ၊_________________"
            'e.Graphics.DrawString(Lsler, Ft11b, Brushes.Black, 25, 960 - yy)
            e.Graphics.DrawString(x_SRemark, Ft11b, Brushes.Black, 25, 1000 - yy)

            e.Graphics.DrawString(P_lbl_1, Ft11b, Brushes.Black, 483, 980 - yy + 5)
            e.Graphics.DrawString(P_Dta_1, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_1, Ft11b) + 3), 980 - yy + 5)

            e.Graphics.DrawString(P_lbl_2, Ft11b, Brushes.Black, 483, 1020 - yy + 5)
            e.Graphics.DrawString(P_Dta_2, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_2, Ft11b) + 3), 1020 - yy + 5)

            'e.Graphics.DrawString(P_lbl_3, Ft11b, Brushes.Black, 377, 1060 - yy + 5)
            'e.Graphics.DrawString(P_Dta_3, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_3, Ft11b) + 3), 1060 - yy + 5)

            'e.Graphics.DrawString(P_lbl_4, Ft11b, Brushes.Black, 377, 1100 - yy + 5)
            'e.Graphics.DrawString(P_Dta_4, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_4, Ft11b) + 3), 1100 - yy + 5)
            '&&&&&&&&&&&&&
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft11b, Brushes.Black, 483, 1060 - yy + 5)
            e.Graphics.DrawString(P_Dta_5, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_5, Ft11b) + 3), 1060 - yy + 5)

            e.Graphics.DrawString(P_lbl_6, Ft11b, Brushes.Black, 483, 1100 - yy + 5)
            e.Graphics.DrawString(P_Dta_6, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_6, Ft11b) + 3), 1100 - yy + 5)

            'e.Graphics.DrawString(P_lbl_7, Ft11b, Brushes.Black, 580, 1060 - yy + 5)
            'e.Graphics.DrawString(P_Dta_7, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_7, Ft11b) + 3), 1060 - yy + 5)

            'e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft11b, Brushes.Black, 580, 1100 - yy + 5)
            'e.Graphics.DrawString(P_Dta_8, Ft11b, Brushes.Black, (805 - Xx) - (GetSize(e, P_Dta_8, Ft11b) + 3), 1100 - yy + 5)
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            'e.Graphics.DrawLine(Pens.Black, 25, 1140 - yy, 805 - Xx, 1140 - yy)
            e.Graphics.DrawLine(Pens.Black, 25, 235, 25, 1140 - yy)
            e.Graphics.DrawLine(Pens.Black, 70, 235, 70, 1140 - yy)
            e.Graphics.DrawLine(Pens.Black, 480, 235, 480, 1140 - yy)
            e.Graphics.DrawString("Page " & (StatusA5Pn / (A4Line)) + 1, Ft11, Brushes.Black, 480, 9070 - yy)
            DCount = StatusA5Pn + (A4Line)
        End If

        Dim Dhigh As Integer = 270
        For i As Integer = 1 + StatusA5Pn To DCount
            Dhigh += 25
            Dim S1, S3 As String
            S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
            S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft11, Brushes.Black, 35, Dhigh)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, Ft11, Brushes.Black, 75, Dhigh)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft11, Brushes.Black, 485, Dhigh)
            e.Graphics.DrawString(S1, Ft11, Brushes.Black, (700 - Xx) - GetSize(e, S1, Ft11), Dhigh)
            e.Graphics.DrawString(S3, Ft11, Brushes.Black, (805 - Xx) - GetSize(e, S3, Ft11), Dhigh)
        Next
    End Sub

#Region "A5"
    Private Sub A5Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim Xx As Integer = 96
        Dim Hildr As Integer = 96
        If x_A5Middle = 0 Then
            Hildr = -55
            Xx = -20
        End If

        MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft12b)
        MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
        MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 115, Ft10b)
        MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 140, Ft9b)

        e.Graphics.DrawString("Name", Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString("Vr. No.", Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 400 + Xx, 192)
        e.Graphics.DrawString("Address", Ft9, Brushes.Black, 30 + Xx, 195)
        e.Graphics.DrawString("Date", Ft9, Brushes.Black, 365 + Xx, 195)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 192)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 410 + Xx, 167)

        e.Graphics.DrawLine(Pens.Black, 75 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawLine(Pens.Black, 400 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.Black, 75 + Xx, 185 + 25, 355 + Xx, 185 + 25)
        e.Graphics.DrawLine(Pens.Black, 410 + Xx, 185 + 25, 565 + Xx, 185 + 25)

        e.Graphics.DrawString("NO", Ft10b, Brushes.Black, 40 + Xx - 5, 200 + 25)
        e.Graphics.DrawString("DESCRIPTION", Ft10b, Brushes.Black, 160 + Xx - 5, 200 + 25)
        e.Graphics.DrawString("QTY", Ft10b, Brushes.Black, 328 + Xx - 5, 200 + 25)
        e.Graphics.DrawString("PRICE", Ft10b, Brushes.Black, 405 + Xx - 5, 200 + 25)
        e.Graphics.DrawString("TOTAL", Ft10b, Brushes.Black, 500 + Xx - 5, 200 + 25)

        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 195 + 25, 565 + Xx, 195 + 25)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225 + 25, 565 + Xx, 225 + 25)

        e.Graphics.DrawLine(Pens.Black, 375 + Xx, 220, 375 + Xx, 650)
        e.Graphics.DrawLine(Pens.Black, 465 + Xx, 220, 465 + Xx, 770)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 220, 565 + Xx, 770)

        Dim DCount As Integer
        If StatusA5 = True Then
            e.Graphics.DrawString("Cashier: " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, 660)
            e.Graphics.DrawString(x_SRemark & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, 680)

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 650, 565 + Xx, 650)

            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 680, 565 + Xx, 680)
            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 710, 565 + Xx, 710)
            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 740, 565 + Xx, 740)
            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 770, 565 + Xx, 770)

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 220, 30 + Xx, 650)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 220, 65 + Xx, 650)
            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 220, 310 + Xx, 770)

            'e.Graphics.DrawLine(Pens.Black, 376 + Xx, 650, 376 + Xx, 770)

            'e.Graphics.DrawLine(Pens.Black, 275 + Xx, 650, 275 + Xx, 770)
            'e.Graphics.DrawLine(Pens.Black, 185 + Xx, 650, 185 + Xx, 770)
            '@@@
            e.Graphics.DrawString(P_lbl_1, Ft10b, Brushes.Black, 315 + Xx, 690 - 34)
            e.Graphics.DrawString(P_Dta_1, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_1, Ft10b) + 3) + Xx, 690 - 34)

            e.Graphics.DrawString(P_lbl_2, Ft10b, Brushes.Black, 315 + Xx, 720 - 34)
            e.Graphics.DrawString(P_Dta_2, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_2, Ft10b) + 3) + Xx, 720 - 34)

            'e.Graphics.DrawString(P_lbl_3, Ft10b, Brushes.Black, 186 + Xx, 750 - 34)
            'e.Graphics.DrawString(P_Dta_3, Ft10b, Brushes.Black, (372) - (GetSize(e, P_Dta_3, Ft10b) + 3) + Xx, 750 - 34)

            'e.Graphics.DrawString(P_lbl_4, Ft10b, Brushes.Black, 186 + Xx, 780 - 34)
            'e.Graphics.DrawString(P_Dta_4, Ft10b, Brushes.Black, (372) - (GetSize(e, P_Dta_4, Ft10b) + 3) + Xx, 780 - 34)
            '@@@
            e.Graphics.DrawString(P_lbl_5, Ft10b, Brushes.Black, 315 + Xx, 750 - 34)
            e.Graphics.DrawString(P_Dta_5, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_5, Ft10b) + 3) + Xx, 750 - 34)

            e.Graphics.DrawString(P_lbl_6, Ft10b, Brushes.Black, 315 + Xx, 780 - 34)
            e.Graphics.DrawString(P_Dta_6, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_6, Ft10b) + 3) + Xx, 780 - 34)

            'e.Graphics.DrawString(P_lbl_7, Ft10b, Brushes.Black, 378 + Xx, 750 - 34)
            'e.Graphics.DrawString(P_Dta_7, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_7, Ft10b) + 3) + Xx, 750 - 34)

            'e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft10b, Brushes.Black, 378 + Xx, 780 - 34)
            'e.Graphics.DrawString(P_Dta_8, Ft10b, Brushes.Black, (565) - (GetSize(e, P_Dta_8, Ft10b) + 3) + Xx, 780 - 34)

            DCount = Prt_Vr_DGV.RowCount - 1
        Else

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 770, 565 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 220, 30 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 220, 65 + Xx, 770)
            e.Graphics.DrawLine(Pens.Black, 310 + Xx, 220, 310 + Xx, 770)

            e.Graphics.DrawString("Page " & (StatusA5Pn / A5Line) + 1, Ft8, Brushes.Black, 35 + Xx, 775)
            DCount = StatusA5Pn + A5Line
        End If

        Dim Dhigh As Integer = 205 + 25
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, Dhigh)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 310 + Xx, Dhigh)
                e.Graphics.DrawString(S1, Ft10, Brushes.Black, (465 - GetSize(e, S1, Ft10b)) + Xx, Dhigh)
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (565) - GetSize(e, S3, Ft10b) + Xx, Dhigh)
            End If
        Next
    End Sub
#End Region
    Private Sub Inc3Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        'Dim nLeft As Integer = 0
        Dim Yxis As Integer = 0
        If std_DfSlip3 = True Then
            e.Graphics.DrawImage(DfSlip3_img, 1, 1, 50, 50)
        End If
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                MeasureStringWidthCent(e, x_SName & Fr_Ft, 293, Yxis, New Font("Pyidaungsu", 14, FontStyle.Regular))
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, New Font("Pyidaungsu", 14, FontStyle.Regular), Brushes.Black, 55, Yxis)
            End If
            Yxis += 35
        End If
        If x_SType <> "" Then
            'MeasureStringWidthCent(e, ShopDetail(1) & Fr_Ft, 293, Yxis, Ft10)
            If std_DfSlip3 = False Then
                MeasureStringWidthCent(e, x_SType & Fr_Ft, 293, Yxis, New Font("Zawgyi-One", 10, FontStyle.Bold))
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, New Font("Zawgyi-One", 10, FontStyle.Bold), Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            'MeasureStringWidthCent(e, ShopDetail(2) & Fr_Ft, 293, Yxis, Ft9)
            If std_DfSlip3 = False Then
                MeasureStringWidthCent(e, x_SAddress & Fr_Ft, 293, Yxis, New Font("Pyidaungsu", 9, FontStyle.Regular))
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, New Font("Pyidaungsu", 9, FontStyle.Regular), Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SPhNo <> "" Then
            MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 293, Yxis, Ft9)
            Yxis += 30
        End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 293, Yxis, Ft8)
            Yxis += 25
        End If
        e.Graphics.DrawString("Vr. No: " & V_VrNo, Ft8, Brushes.Black, 2, Yxis + 10)
        Yxis += 25
        e.Graphics.DrawString("Date: " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Name: " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        Yxis += 30
        'e.Graphics.DrawString("QTY_____________________PRICE_AMOUNT", Ft8b, Brushes.Black, 0, Yxis - 20)
        'e.Graphics.DrawString("QTY_____DESCRIPTION_____PRICE_AMOUNT", Ft8b, Brushes.Black, 0, Yxis - 20)
        e.Graphics.DrawString("___DESCRIPTION____QTY___PRICE_AMOUNT", Ft8b, Brushes.Black, 0, Yxis - 20)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)

        Dim DCount As Integer = Prt_Vr_DGV.RowCount - 1
        Yxis += 5
        For i As Integer = 1 To DCount
            Dim Price As String = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
            Dim Amount As String = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft8, Brushes.Black, 112, Yxis) ' စဥ္
            e.Graphics.DrawString(Price, Ft8, Brushes.Black, (250) - (GetSize(e, Price, Ft8) + 50), Yxis) 'Tot
            e.Graphics.DrawString(Amount, Ft8, Brushes.Black, (250) - GetSize(e, Amount, Ft8), Yxis) 'Tot
            Yxis += 25 * MeasureStringWidthMenu(e, Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, 110, 1, Yxis, Ft8)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        Yxis += 10
        'e.Graphics.DrawString(P_Dta_Qty, New Font("Pyidaungsu", 8, FontStyle.Bold), Brushes.Black, 1, Yxis)
        e.Graphics.DrawString(P_lbl_1 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        e.Graphics.DrawString(P_Dta_1, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_1, Ft8b), Yxis)
        Yxis += 22
        e.Graphics.DrawString(P_lbl_2 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        e.Graphics.DrawString(P_Dta_2, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_2, Ft8b), Yxis)
        'Yxis += 22
        'e.Graphics.DrawString(P_lbl_3 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        'e.Graphics.DrawString(P_Dta_3, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_3, Ft8b), Yxis)
        'Yxis += 22
        'e.Graphics.DrawString(P_lbl_4 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        'e.Graphics.DrawString(P_Dta_4, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_4, Ft8b), Yxis)
        Yxis += 22
        e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        e.Graphics.DrawString(P_Dta_5, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_5, Ft8b), Yxis)
        Yxis += 22
        e.Graphics.DrawString(P_lbl_6 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        e.Graphics.DrawString(P_Dta_6, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_6, Ft8b), Yxis)
        'Yxis += 22
        'e.Graphics.DrawString(P_lbl_7 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        'e.Graphics.DrawString(P_Dta_7, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_7, Ft8b), Yxis)
        'Yxis += 22
        'e.Graphics.DrawString(P_lbl_8 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        'e.Graphics.DrawString(P_Dta_8, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_8, Ft8b), Yxis)
        'Yxis += 22
        'e.Graphics.DrawString(P_lbl_9 & Fr_Ft, Ft8b, Brushes.Black, 90, Yxis)
        'e.Graphics.DrawString(P_Dta_9, Ft8b, Brushes.Black, (250) - GetSize(e, P_Dta_9, Ft8b), Yxis)
        Yxis += 30
        MeasureStringWidth(e, x_SRemark & Fr_Ft, 280, 0, Yxis, Ft8b)
    End Sub

    Public Sub MeasureStringWidthCentA5(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        Dim stringSize As New SizeF 
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        Dim xx As Integer = (((StrSize) - (stringSize.Width)) / 2) - 100
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2)
    End Sub
    Public Sub MeasureStringWidth(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2)
    End Sub
    Public Function MeasureStringWidthMenu(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x1 As Integer, ByVal x2 As Integer, ByVal stringFont As Font) As Integer
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        Dim PlusYx As Integer = 0
        'cleanString = Replace(CboShop.Text, "Address:", "")
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            strNew = Mid(Str, 1, Str.Count - gk)
            stringSize = e.Graphics.MeasureString(strNew, stringFont, stringWidth)
            gk += 1
        End While
        If gk = 1 Then
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, x1, x2 + (25 * PlusYx))
        Else
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, x1, x2 + (25 * PlusYx))
        End If
        If strNew <> Str And gk > 1 Then
            Dim str2line As String = Replace(Str, strNew, "")
            Str = str2line
            PlusYx += 1
            GoTo A
        End If
        Return PlusYx
    End Function

    Public Sub MeasureStringWidthCent(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font)
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        While stringSize.Width > StrSize
            Str = Mid(Str, 1, Str.Count - 1)
            stringSize = e.Graphics.MeasureString(Str, stringFont, stringWidth)
        End While
        Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
        e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2)
    End Sub

    Public Function GetSize(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal Ft As Font) As Double
        Dim stringWidth As Integer = 10000 ' StrSize ' 200
        ' Measure string. 
        Dim stringSize As New SizeF
        stringSize = e.Graphics.MeasureString(Str, Ft, stringWidth)
        Return stringSize.Width
    End Function


End Module
