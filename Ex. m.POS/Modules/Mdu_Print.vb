Imports System.Drawing.Printing
Imports System.Drawing.Text


Module Mdu_Print
    Dim Inch4Line As Integer = 50
    Dim A5Line As Integer = 20
    Dim A4Line As Integer = 25
    Dim StatusA5 As Boolean
    Dim StatusA5Pn As Integer

    Public Ft8i As Font = New Font("Pyidaungsu", 8, FontStyle.Italic)
    Public Ft7i As Font = New Font("Pyidaungsu", 7, FontStyle.Italic)

    Public Ft8 As Font = New Font("Pyidaungsu", 8, FontStyle.Regular)
    Public Ft8b As Font = New Font("Pyidaungsu", 8, FontStyle.Bold)

    Public Ft9 As Font = New Font("Pyidaungsu", 9, FontStyle.Regular)
    Public Ft9b As Font = New Font("Pyidaungsu", 9, FontStyle.Bold)

    Public Ft10 As Font = New Font("Pyidaungsu", 10, FontStyle.Regular)
    Public Ft10b As Font = New Font("Pyidaungsu", 10, FontStyle.Bold)

    Public Ft11 As Font = New Font("Pyidaungsu", 11, FontStyle.Regular)
    Public Ft11b As Font = New Font("Pyidaungsu", 11, FontStyle.Bold)
    Public Ft11I As Font = New Font("Pyidaungsu", 11, FontStyle.Italic)

    Public Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12b As Font = New Font("Pyidaungsu", 12, FontStyle.Bold)

    Public Ft13 As Font = New Font("Pyidaungsu", 13, FontStyle.Regular)
    Public Ft13b As Font = New Font("Pyidaungsu", 13, FontStyle.Bold)

    Public Ft14 As Font = New Font("Pyidaungsu", 14, FontStyle.Regular)
    Public Ft14b As Font = New Font("Pyidaungsu", 14, FontStyle.Bold)
    Public Ft14I As Font = New Font("Pyidaungsu", 14, FontStyle.Italic)

    Public Ft15 As Font = New Font("Pyidaungsu", 15, FontStyle.Regular)
    Public Ft15b As Font = New Font("Pyidaungsu", 15, FontStyle.Bold)

    Public Ft16 As Font = New Font("Pyidaungsu", 16, FontStyle.Regular)
    Public Ft16b As Font = New Font("Pyidaungsu", 16, FontStyle.Bold)

    Public Ft17 As Font = New Font("Pyidaungsu", 17, FontStyle.Regular)
    Public Ft17b As Font = New Font("Pyidaungsu", 17, FontStyle.Bold)

    'Dim Ft12 As Font = New Font("Pyidaungsu", 12, FontStyle.Regular)
    Public Ft12_I As Font = New Font("Pyidaungsu", 12, FontStyle.Italic)

    Public Ft25 As Font = New Font("Pyidaungsu", 25, FontStyle.Regular)
    Public Ft25b As Font = New Font("Pyidaungsu", 25, FontStyle.Bold)

    Public Ft18 As Font = New Font("Pyidaungsu", 18, FontStyle.Regular)
    Public Ft18b As Font = New Font("Pyidaungsu", 18, FontStyle.Bold)

    Public VouFont As Font = Nothing

    Dim P_lbl_1 As String
    Dim P_lbl_2 As String
    Dim P_lbl_3 As String
    Dim P_lbl_4 As String
    Dim P_lbl_5 As String
    Dim P_lbl_6 As String
    Dim P_lbl_7 As String
    Dim P_lbl_8 As String
    Dim P_lbl_9 As String
    Dim P_lbl_10 As String
    'Dim P_lbl_11 As String

    Dim P_Dta_1 As String
    Dim P_Dta_2 As String
    Dim P_Dta_3 As String
    Dim P_Dta_4 As String
    Dim P_Dta_5 As String
    Dim P_Dta_6 As String
    Dim P_Dta_7 As String
    Dim P_Dta_8 As String
    Dim P_Dta_9 As String
    Dim P_Dta_10 As String
    'Dim P_Dta_11 As String

    Dim C_Name As String
    Dim C_Address As String
    Dim C_Ph As String
    Dim V_VrNo As String
    Dim V_DTime As String
    Dim V_Prv_Amt As String
    Dim V_Chashier As String
    'Dim V_CarNo As String
    'Dim V_PumpNo As String

    Dim P_Dta_DeliRmk As String = ""
    Dim P_Dta_DeliCOD As String = ""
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
    'Public DfA4A5_img As Image
    'Public DfSlip3_img As Image
    Public std_DfA4A5 As Boolean
    Public std_DfSlip3 As Boolean
    Dim UdLine6 As Integer

    'Public Config_PrinterName As String = ""

    Public vr_Title_No As String
    Public Vr_Title_Description As String
    Public Vr_Title_Qty_A4 As String
    Public Vr_Title_Qty_A5 As String
    Public Vr_Title_Unit As String
    Public Vr_Title_Price As String
    Public Vr_Titlte_Total As String
    Public Vr_Titlte_Slip As String
    Public Vr_Titlte_Slip2 As String
    Public Vr_Title_Dis_A4A5 As String

    Public Vr_Banner_Name As String
    Public Vr_Banner_Addr As String
    Public Vr_Banner_Vr As String
    Public Vr_Banner_Date As String
    Public Vr_Banner_Cashier As String

    Public Vr_Footer_SubTotal As String
    Public Vr_Footer_Dis As String
    Public Vr_Footer_Total As String
    Public Vr_Footer_Tax As String
    Public Vr_Footer_FOC As String

    Public Vr_Footer_Crd_TotalRem As String
    Public Vr_Footer_Ca_Cash As String
    Public Vr_Footer_Crd_Cash As String
    Public Vr_Footer_Change As String
    Public Vr_Footer_Crd_Rem As String
    Public Vr_Footer_Crd_NowRem As String
    Public A4img_vr As Image
    Public A4img_vrStd As Boolean

    Public A5img_vr As Image
    Public A5img_vrStd As Boolean

    Public Slipimg_vr As Image
    Public Slipimg_vrStd As Boolean
    Public VrSaleOrPurchase As String = ""

    Public VouFooterList As List(Of Tuple(Of String, String, Boolean))
    Private CurrentRow As Integer = 0
    Private pageNo As Integer = 1

    Private Temp_x_CrPrintStyle As String
    Private Temp_x_VrInDis As Integer
    Public Sub VrLanCheck()
        If x_VrMyanmar = True Then
            vr_Title_No = "စဉ်" & Fr_Ft
            Vr_Title_Description = "ပစ္စည်းအမည်" & Fr_Ft
            Vr_Title_Qty_A4 = "အရေအတွက်" & Fr_Ft
            Vr_Title_Qty_A5 = "အရေအတွက်" & Fr_Ft ' "ဈေး" & Fr_Ft
            Vr_Title_Unit = "ယူနစ်" & Fr_Ft
            Vr_Title_Dis_A4A5 = "လျော့ငွေ" & Fr_Ft
            Vr_Title_Price = "ဈေးနှုန်း" & Fr_Ft
            Vr_Titlte_Total = "သင့်ငွေ" & Fr_Ft

            'Vr_Titlte_Slip = "ပစ္စည်းအမည်                                           နှုန်း         သင့်ငွေ" & Fr_Ft
            Vr_Titlte_Slip = "ပစ္စည်းအမည်                     အရေအတွက်   နှုန်း        သင့်ငွေ" & Fr_Ft

            Vr_Titlte_Slip2 = "ပစ္စည်းအမည်                          သင့်ငွေ" & Fr_Ft
            Vr_Banner_Name = "အမည်" & Fr_Ft
            Vr_Banner_Addr = "လိပ်စာ" & Fr_Ft
            Vr_Banner_Vr = "ဘောင်ချာ" & Fr_Ft
            Vr_Banner_Date = "ရက်စွဲ" & Fr_Ft
            Vr_Banner_Cashier = "ဝန်ထမ်း" & Fr_Ft

            Vr_Footer_SubTotal = "စုစုပေါင်း" & Fr_Ft
            Vr_Footer_Dis = "လျော့ငွေ" & Fr_Ft
            Vr_Footer_Total = "သင့်ငွေ" & Fr_Ft
            Vr_Footer_Ca_Cash = "ပေးငွေ" & Fr_Ft
            Vr_Footer_Crd_Cash = "စရံ/ပေးချေငွေ" & Fr_Ft
            Vr_Footer_Crd_Rem = "ယခင်ကျန်ငွေ" & Fr_Ft
            Vr_Footer_Change = "အမ်းငွေ" & Fr_Ft

            Vr_Footer_Crd_TotalRem = "စုစုပေါင်းကျန်ငွေ" & Fr_Ft
            Vr_Footer_Crd_NowRem = "ယခုကျန်ငွေ" & Fr_Ft
            Vr_Footer_Tax = "အခွန် (" & get_TaxPer & ") %" & Fr_Ft
            Vr_Footer_FOC = "FOC"
        Else
            vr_Title_No = "No"
            Vr_Title_Description = "DESCRIPTION"
            Vr_Title_Qty_A4 = "QUANTITY"
            Vr_Title_Qty_A5 = "QTY"
            Vr_Title_Unit = "Unit" & Fr_Ft
            Vr_Title_Dis_A4A5 = "DISCOUNT"
            Vr_Title_Price = "PRICE"
            Vr_Titlte_Total = "TOTAL"
            Vr_Footer_Tax = "Tax (" & get_TaxPer & ") %"
            Vr_Footer_FOC = "FOC"
            'Vr_Titlte_Slip = "DESCRIPTION                                         PRICE  AMOUNT"
            Vr_Titlte_Slip = "DESCRIPTION                           QUANITY  PRICE  AMOUNT"
            Vr_Titlte_Slip2 = "DESCRIPTION                      AMOUNT"

            Vr_Banner_Name = "Name"
            Vr_Banner_Addr = "Address"
            Vr_Banner_Vr = "Vr. No."
            Vr_Banner_Date = "Date"
            Vr_Banner_Cashier = "Staff"

            Vr_Footer_SubTotal = "Sub Total"
            Vr_Footer_Dis = "Discount"
            Vr_Footer_Total = "Total"
            Vr_Footer_Ca_Cash = "Cash"
            Vr_Footer_Crd_Cash = "Paid"
            Vr_Footer_Crd_Rem = "Previous Balance"
            Vr_Footer_Crd_TotalRem = "Total balance" & Fr_Ft
            Vr_Footer_Crd_NowRem = "Now balance" & Fr_Ft
            Vr_Footer_Change = "Change"
        End If
    End Sub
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
    Public Sub Global_Print(ByVal Ar_lbl() As String, ByVal Ar_Dta() As String, ByVal Ar_Vr() As String, ByVal Prv_ As Boolean,
                            ByVal P_Name As String, ByVal P_Size As String, ByVal Cur_Name As String, ByVal isVou As Integer,
                            ByVal getPrintStyle As String, ByVal get_VrInDis As Integer) ', ByVal pType As String)
        Temp_x_CrPrintStyle = getPrintStyle
        Temp_x_VrInDis = get_VrInDis
        P_lbl_1 = Ar_lbl(0)
        P_lbl_2 = Ar_lbl(1)
        P_lbl_3 = Ar_lbl(2)
        P_lbl_4 = Ar_lbl(3)
        P_lbl_5 = Ar_lbl(4)
        P_lbl_6 = Ar_lbl(5)
        P_lbl_7 = Ar_lbl(6)
        P_lbl_8 = Ar_lbl(7)
        P_lbl_9 = Ar_lbl(8)
        P_lbl_10 = Ar_lbl(9)
        'P_lbl_11 = Ar_lbl(10)

        P_Dta_1 = Ar_Dta(0)
        P_Dta_2 = Ar_Dta(1)
        P_Dta_3 = Ar_Dta(2)
        P_Dta_4 = Ar_Dta(3)
        P_Dta_5 = Ar_Dta(4)
        P_Dta_6 = Ar_Dta(5)
        P_Dta_7 = Ar_Dta(6)
        P_Dta_8 = Ar_Dta(7)
        P_Dta_9 = Ar_Dta(8)
        P_Dta_10 = Ar_Dta(9)
        'P_Dta_11 = Ar_Dta(10)
        C_Name = Cur_Name ' Ar_Vr(0)
        C_Address = Ar_Vr(1)
        C_Ph = Ar_Vr(2)
        V_VrNo = Ar_Vr(3)
        V_DTime = Ar_Vr(4)
        V_Chashier = Ar_Vr(5)
        P_Dta_Qty = Ar_Vr(6)

        VrSaleOrPurchase = Ar_Vr(6)
        P_Dta_DeliRmk = Ar_Vr(7)
        P_Dta_DeliCOD = Ar_Vr(8)

        'V_CarNo = Ar_Vr(9)
        'V_PumpNo = Ar_Vr(10)

        'VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        'VouFooterList.Add(Tuple.Create(P_lbl_1, P_Dta_1, False))
        'VouFooterList.Add(Tuple.Create(P_lbl_2, P_Dta_2, False))
        ''VouFooterList.Add(Tuple.Create("အခွန်", "0", False))
        ''VouFooterList.Add(Tuple.Create("FOC", "0", False))
        'VouFooterList.Add(Tuple.Create(P_lbl_5, P_Dta_5, True))
        'VouFooterList.Add(Tuple.Create(P_lbl_6, P_Dta_6, False))
        'VouFooterList.Add(Tuple.Create(P_lbl_10, P_Dta_10, False))
        'VouFooterList.Add(Tuple.Create(P_lbl_7, P_Dta_7, False))
        'Prt_Vr_DGV_2.Rows.Clear()
        If Prt_Vr_DGV_2.RowCount > 1 Then
            ToPrintBouchar(Prv_, P_Name, P_Size, isVou)
            'PrintTest(Prv_, P_Name, P_Size)
        End If
    End Sub
    Private Sub PrintTest(ByVal Prw As Boolean, ByVal PName As String, ByVal PSize As String)
        Dim pd As New PrintPreviewDialog
        Dim pdoc As New PrintDocument
        Dim df_wdh As Integer = 205 - 3

        If Temp_x_VrInDis = 0 Then df_wdh += 70
        PrClPrint(df_wdh, Ft10)
        AddHandler pdoc.PrintPage, AddressOf PrintPage_A4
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
        Dim pp As New PrintPreviewDialog With {.Document = pdoc}
        pp.Width = 827
        pp.Height = 1169
        For j As Integer = 1 To x_VrPrtCopy
            If Prw = True Then
                'pd.Document = pdoc
                pp.WindowState = FormWindowState.Maximized
                pp.ShowDialog()
            Else
                pdoc.Print()
            End If
        Next
    End Sub
    Private Sub ToPrintBouchar(ByVal Prw As Boolean, ByVal PName As String, ByVal PSize As String, ByVal isVou_ As Integer) ', ByVal vType As String)
        Try
            Dim rowOrg As Integer = Prt_Vr_DGV_2.RowCount - 1
            Select Case PSize
                Case "A4"
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    Dim df_wdh As Integer = 400 - 3
                    'If x_VrInUnitPrice = 0 Then df_wdh += 70
                    If Temp_x_VrInDis = 0 Then
                        df_wdh += 70
                    Else
                        df_wdh = df_wdh - 10
                    End If
                    'PrintPage_A4_UnitOne
                    Select Case isVou_
                        Case 1
                            If x_VrOneUnit = 1 Then
                                PrClPrintOneUnit(df_wdh - 100, Ft11)
                                AddHandler pdoc.PrintPage, AddressOf PrintPage_A4_UnitOne
                            Else
                                PrClPrint(df_wdh, Ft11)
                                AddHandler pdoc.PrintPage, AddressOf PrintPage_A4
                            End If
                        Case 0
                            PrClPrint_Transfer(550, Ft11)
                            AddHandler pdoc.PrintPage, AddressOf PrintPage_A4_CreditPaid
                        Case 2
                            PrClPrintOneUnit(680, Ft11)
                            AddHandler pdoc.PrintPage, AddressOf PrintPage_A4_Empty
                    End Select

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
                    Dim pp As New PrintPreviewDialog With {.Document = pdoc}
                    pp.Width = 827
                    pp.Height = 1169
                    For j As Integer = 1 To x_VrPrtCopy
                        If Prw = True Then
                            pp.WindowState = FormWindowState.Maximized
                            pp.ShowDialog()
                        Else
                            pdoc.Print()
                        End If
                    Next
                Case "A5"
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    Dim df_wdh As Integer = 285
                    If Temp_x_VrInDis = 0 Then df_wdh += 70
                    Select Case isVou_
                        Case 1 ' Sale Purchase Vou 
                            If x_VrOneUnit = 1 Then
                                PrClPrintOneUnit(df_wdh - 70, Ft10)
                                AddHandler pdoc.PrintPage, AddressOf PrintPage_A5OneUnit
                            Else
                                PrClPrint(df_wdh, Ft10)
                                AddHandler pdoc.PrintPage, AddressOf PrintPage_A5
                            End If
                        Case 0 ' No Sale Purchase Vou 
                            PrClPrint_Transfer(420, Ft10)
                            AddHandler pdoc.PrintPage, AddressOf PrintPage_A5_CreditPaid
                        Case 2 'Customized
                            PrClPrintOneUnit(480, Ft10)
                            AddHandler pdoc.PrintPage, AddressOf PrintPage_A5_Empty
                    End Select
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
                    Dim pp As New PrintPreviewDialog With {.Document = pdoc}
                    pp.Width = 827
                    pp.Height = 827
                    For j As Integer = 1 To x_VrPrtCopy
                        If Prw = True Then
                            pp.WindowState = FormWindowState.Maximized
                            pp.ShowDialog()
                        Else
                            pdoc.Print()
                        End If
                    Next

                Case "4 in Paper"
                    PrClPrint(200, Ft10)
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    AddHandler pdoc.PrintPage, AddressOf Inch4Print
                    Dim a As New System.Drawing.Printing.PaperSize("A5 (210 x 148 mm)", 430, 1600)
                    a.Width = 430
                    a.Height = 1600
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName ' PrinterName
                    StatusA5 = False
                    Dim rowcz As Integer = Prt_Vr_DGV.RowCount - 1
                    Dim UndLine As Integer = 5

                    Dim lop As Integer = GetNumPage(rowcz, Inch4Line, UndLine) ''rowcz, A5Line, UndLine)
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * Inch4Line
                        For j As Integer = 1 To x_VrPrtCopy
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

                    'If St_TypeOfShop <> 2 Then
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    Dim rw As Integer = 1600

                    Select Case isVou_
                        Case 1 ' Sale Purchase Vou 
                            If x_VrOneUnit = 1 Then
                                PrClPrintOneUnit(130, Ft8)
                            Else
                                PrClPrint(130 + 40, Ft8)
                            End If
                            AddHandler pdoc.PrintPage, AddressOf Inc3Print
                        Case 0
                            PrClPrint_Transfer(210, Ft8)
                            AddHandler pdoc.PrintPage, AddressOf Inc3Print_CreditPaid
                        Case 2
                            PrClPrintOneUnit(245, Ft8)
                            AddHandler pdoc.PrintPage, AddressOf Inc3Print_Empty
                    End Select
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
                    'New
                    Dim rowc As Integer = Prt_Vr_DGV.RowCount
                    StatusA5 = False
                    Dim lop As Integer = 1
                    If rowc > 50 Then
                        lop = (rowc \ 50)
                        If rowc Mod 50 <> 0 Then
                            lop = lop + 1
                        End If
                    End If
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * 50
                        For j As Integer = 1 To x_VrPrtCopy
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next

                Case "2 in Slip"
                    Dim pd As New PrintPreviewDialog
                    Dim pdoc As New PrintDocument
                    Select Case isVou_
                        Case 1 ' Sale Purchase Vou 
                            PrClPrint(95 + 55, Ft8)
                            AddHandler pdoc.PrintPage, AddressOf Inc2Print
                        Case 0
                            PrClPrint_Transfer(135, Ft8)
                            AddHandler pdoc.PrintPage, AddressOf Inc2Print_CreditPaid
                        Case 2
                            PrClPrintOneUnit(180, Ft8)
                            AddHandler pdoc.PrintPage, AddressOf Inc2Print_Empty
                    End Select

                    Dim rw As Integer = 1650
                    Dim a As New System.Drawing.Printing.PaperSize("Slip (58 x ... mm)", rw, 228)
                    a.Width = 228
                    a.Height = rw
                    Dim ps As New PageSettings
                    ps.PaperSize = a
                    ps.Margins.Top = 10
                    ps.Margins.Bottom = 10
                    ps.Margins.Left = 0
                    ps.Margins.Right = 0
                    pdoc.DefaultPageSettings = ps
                    pdoc.PrinterSettings.PrinterName = PName 'PrinterName
                    'New
                    Dim rowc As Integer = Prt_Vr_DGV.RowCount
                    StatusA5 = False
                    Dim lop As Integer = 1
                    If rowc > 50 Then
                        lop = (rowc \ 50)
                        If rowc Mod 50 <> 0 Then
                            lop = lop + 1
                        End If
                    End If
                    StatusA5Pn = 0
                    For i As Integer = 0 To lop - 1
                        If i = lop - 1 Then StatusA5 = True
                        StatusA5Pn = i * 50
                        For j As Integer = 1 To x_VrPrtCopy
                            If Prw = True Then
                                pd.Document = pdoc
                                pd.WindowState = FormWindowState.Maximized
                                pd.ShowDialog()
                            Else
                                pdoc.Print()
                            End If
                        Next
                    Next

            End Select
        Catch Ex As Exception
            MsgBox("Error:: " & Ex.Message)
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
    Private Sub PrClPrint(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                PreCalStrWidth_New(.Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
            End With
        Next
        ' Prt_Vr_DGV_2.Rows(i).Cells(1).Value
    End Sub
    Private Sub PrClPrintOneUnit(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                PreCalStrWidth_OneUnit(.Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
            End With
        Next
    End Sub
    Private Sub PrClPrint_Transfer(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
        Prt_Vr_DGV.Rows.Clear()
        For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
            With Prt_Vr_DGV_2.Rows(i)
                PreCalStrWidth_OneUnit(.Cells(1).Value.ToString & ", " & .Cells(2).Value.ToString & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(3).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
            End With
        Next
    End Sub
    '    Public Function PreCalStrWidth(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String) As Integer
    '        Dim DplyStr As String = Str
    '        Dim PlusYx As Integer = 0
    'A:      Dim strNew As String = ""
    '        Dim stringSize As New SizeF
    '        Dim gk As Integer = 1
    '        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
    '        While stringSize.Width > StrSize
    '            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
    '            stringSize = TextRenderer.MeasureText(strNew, stringFont)
    '            gk += 1
    '        End While
    '        Dim PrtStr As String = ""
    '        If gk = 1 Then
    '            PrtStr = DplyStr
    '        Else
    '            PrtStr = strNew
    '        End If
    '        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
    '        Prt_Vr_DGV.Rows.Add()
    '        If PlusYx = 0 Then
    '            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
    '            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
    '            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
    '            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
    '            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
    '            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
    '        Else
    '            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
    '            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
    '        End If
    '        If strNew <> DplyStr And gk > 1 Then
    '            Dim str2line As String = Replace(DplyStr, strNew, "")
    '            DplyStr = str2line
    '            PlusYx += 1
    '            GoTo A
    '        End If
    '        Return PlusYx
    '    End Function
    'Private Sub PrClPrint_SM2(ByVal VrLineLimitSize As Integer, ByVal VrLineFont As Font)
    '    Prt_Vr_DGV.Rows.Clear()
    '    For i As Integer = 0 To Prt_Vr_DGV_2.RowCount - 2
    '        With Prt_Vr_DGV_2.Rows(i)
    '            PreCalStrWidth_NewSm2(.Cells(1).Value & Fr_Ft, VrLineLimitSize, VrLineFont, .Cells(2).Value, .Cells(3).Value, .Cells(4).Value, .Cells(0).Value, .Cells(5).Value, .Cells(6).Value)
    '        End With
    '    Next
    'End Sub
    '    Public Function PreCalStrWidth_NewSm2(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String, ByVal Uint_ As String)
    '        Dim DplyStr As String = Str
    '        Dim PlusYx As Integer = 0
    'A:      Dim strNew As String = ""
    '        Dim stringSize As New SizeF
    '        Dim gk As Integer = 1
    '        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
    '        While stringSize.Width > StrSize
    '            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
    '            stringSize = TextRenderer.MeasureText(strNew, stringFont)
    '            gk += 1
    '        End While
    '        Dim PrtStr As String = ""
    '        If gk = 1 Then
    '            PrtStr = DplyStr
    '        Else
    '            PrtStr = strNew
    '        End If
    '        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
    '        Prt_Vr_DGV.Rows.Add()
    '        If PlusYx = 0 Then
    '            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
    '            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
    '            Prt_Vr_DGV.Rows(i).Cells(2).Value = Qt
    '            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
    '            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
    '            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
    '            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
    '        Else
    '            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
    '            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
    '            Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
    '        End If
    '        If strNew <> DplyStr And gk > 1 Then
    '            Dim str2linef As String = DplyStr.Substring(strNew.Length)
    '            DplyStr = str2linef
    '            PlusYx += 1
    '            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
    '            GoTo A
    '        Else
    '            Prt_Vr_DGV.Rows(i).Cells(6).Value = " "
    '        End If
    '        '###########
    '        i = Prt_Vr_DGV.Rows.Count - 1
    '        Prt_Vr_DGV.Rows.Add()
    '        Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(1).Value = Qt & " " & Uint_ & " x " & Prc
    '        Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
    '        Prt_Vr_DGV.Rows(i).Cells(7).Value = "£"
    '        Return PlusYx
    '    End Function
    Public Function PreCalStrWidth_New(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String, ByVal Uint_ As String)
        Dim DplyStr As String = Str
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
        While stringSize.Width > StrSize
            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = DplyStr
        Else
            PrtStr = strNew
        End If
        Dim i As Integer = Prt_Vr_DGV.Rows.Count - 1
        Prt_Vr_DGV.Rows.Add()
        If PlusYx = 0 Then
            Prt_Vr_DGV.Rows(i).Cells(0).Value = no
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = Prc
            Prt_Vr_DGV.Rows(i).Cells(4).Value = Amt
            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
        Else
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
            Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
        End If
        If strNew <> DplyStr And gk > 1 Then
            Dim str2linef As String = DplyStr.Substring(strNew.Length)
            DplyStr = str2linef
            PlusYx += 1
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            GoTo A
        Else
            i = Prt_Vr_DGV.Rows.Count - 1
            Prt_Vr_DGV.Rows.Add()
            Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(1).Value = Qt
            Prt_Vr_DGV.Rows(i).Cells(2).Value = "(" & Qt & ")"
            Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(6).Value = " "
            If (x_CrPrintVrSize = "A4" Or x_CrPrintVrSize = "A5") Then
                Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
            Else
                Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
            End If

        End If
        Return PlusYx
    End Function
    Public Function PreCalStrWidth_OneUnit(ByVal Str As String, ByVal StrSize As Integer, ByVal stringFont As Font, ByVal Qt As String, ByVal Prc As String, ByVal Amt As String, ByVal no As String, ByVal Dis_ As String, ByVal Uint_ As String)
        Dim DplyStr As String = Str
        Dim PlusYx As Integer = 0
A:      Dim strNew As String = ""
        Dim stringSize As New SizeF
        Dim gk As Integer = 1
        stringSize = TextRenderer.MeasureText(DplyStr, stringFont)
        While stringSize.Width > StrSize
            strNew = Mid(DplyStr, 1, DplyStr.Count - gk)
            stringSize = TextRenderer.MeasureText(strNew, stringFont)
            gk += 1
        End While
        Dim PrtStr As String = ""
        If gk = 1 Then
            PrtStr = DplyStr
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
            Prt_Vr_DGV.Rows(i).Cells(5).Value = Dis_
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
        Else
        Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(1).Value = PrtStr
        Prt_Vr_DGV.Rows(i).Cells(2).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
        Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
        End If
        If strNew <> DplyStr And gk > 1 Then
            Dim str2linef As String = DplyStr.Substring(strNew.Length)
            DplyStr = str2linef
            PlusYx += 1
            Prt_Vr_DGV.Rows(i).Cells(6).Value = ""
            GoTo A
        Else
            '    i = Prt_Vr_DGV.Rows.Count - 1
            '    Prt_Vr_DGV.Rows.Add()
            '    Prt_Vr_DGV.Rows(i).Cells(0).Value = ""
            '    Prt_Vr_DGV.Rows(i).Cells(1).Value = Qt
            '    Prt_Vr_DGV.Rows(i).Cells(2).Value = "(" & Qt & ")"
            '    Prt_Vr_DGV.Rows(i).Cells(3).Value = ""
            '    Prt_Vr_DGV.Rows(i).Cells(4).Value = ""
            '    Prt_Vr_DGV.Rows(i).Cells(5).Value = ""
            Prt_Vr_DGV.Rows(i).Cells(6).Value = " "
            '    If (x_CrPrintVrSize = "A4" Or x_CrPrintVrSize = "A5") Then
            '        Prt_Vr_DGV.Rows(i).Cells(7).Value = ""
            '    Else
            '        Prt_Vr_DGV.Rows(i).Cells(7).Value = Uint_
            'End If
        End If
        Return PlusYx
    End Function
    Private Sub Inch4Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        'တစ်ကယ် အသုံးပြုတဲ့ အခါ ပြင်ရန်
        'Dim Xx As Integer = 96
        'Dim Hildr As Integer = 96
        'If x_A5Middle = 0 Then
        '    Hildr = -55
        '    Xx = -20
        'End If
        Dim Xx As Integer = -10
        Dim Hildr As Integer = 0
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 150, 410 + Xx, 150)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 151, 410 + Xx, 151)
        MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 620 + Hildr, 45, Ft16b)
        MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 620 + Hildr, 80, Ft12b)
        MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 620 + Hildr, 105, Ft10b)
        MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 620 + Hildr, 130, Ft9b)
        'End If
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 20 + Xx, 155)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 80 + Xx, 153)
        e.Graphics.DrawLine(Pens.Black, 80 + Xx, 170, 220 + Xx, 170)

        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 230 + Xx, 155)
        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 265 + Xx, 153)
        e.Graphics.DrawLine(Pens.Black, 265 + Xx, 170, 410 + Xx, 170)

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 20 + Xx, 180)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 80 + Xx, 178)
        e.Graphics.DrawLine(Pens.Black, 80 + Xx, 195, 220 + Xx, 195)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 230 + Xx, 180)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 265 + Xx, 178)
        e.Graphics.DrawLine(Pens.Black, 265 + Xx, 195, 410 + Xx, 195)

        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 20 + Xx, 205)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 65 + Xx, 203)
        e.Graphics.DrawLine(Pens.Black, 65 + Xx, 220, 410 + Xx, 220)

        '########################

        e.Graphics.FillRectangle(Brushes.DarkGray, 20 + Xx, 225 + 1, 390, 25 - 2)

        e.Graphics.DrawString(vr_Title_No, Ft9b, Brushes.Black, 20 + Xx, 230)
        e.Graphics.DrawString(Vr_Title_Description, Ft9b, Brushes.Black, 120 + Xx, 230)
        'e.Graphics.DrawString(Vr_Title_Qty_A5, Ft9b, Brushes.Black, 210 + Xx, 230)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 225, 410 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 250, 410 + Xx, 250)

        e.Graphics.DrawString(Vr_Title_Price, Ft9b, Brushes.Black, 265 + Xx, 230)
        e.Graphics.DrawString(Vr_Titlte_Total, Ft9b, Brushes.Black, 350 + Xx, 230)

        Dim DCount As Integer
        'Dim LastLine As Integer
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            If Prt_Vr_DGV.RowCount - 1 > Inch4Line Then 'A5Line Then
                DCount = StatusA5Pn + Inch4Line '' (A5Line)
            Else
                DCount = Prt_Vr_DGV.RowCount - 1
            End If
        End If

        Dim Dhigh As Integer = 225
        For i As Integer = 1 + StatusA5Pn To DCount
            If i <= Prt_Vr_DGV.RowCount - 1 Then
                Dhigh += 25
                Dim S1, S3, S2, S4 As String
                S1 = Prt_Vr_DGV.Rows(i - 1).Cells(3).Value
                S3 = Prt_Vr_DGV.Rows(i - 1).Cells(4).Value
                'S2 = Prt_Vr_DGV.Rows(i - 1).Cells(5).Value
                S4 = Prt_Vr_DGV.Rows(i - 1).Cells(6).Value
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(0).Value, Ft10, Brushes.Black, 25 + Xx, Dhigh)
                'e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value, Ft10, Brushes.Black, 52 + Xx, Dhigh)
                'e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(2).Value & Fr_Ft, Ft10, Brushes.Black, 200 + Xx, Dhigh)
                If Prt_Vr_DGV.Rows(i - 1).Cells(2).Value.ToString = "" Then
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & Fr_Ft, Ft10, Brushes.Black, 52 + Xx, Dhigh)
                Else
                    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(1).Value & " (" & Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & ")" & Fr_Ft, Ft10b, Brushes.Black, 52 + Xx, Dhigh)
                End If
                'e.Graphics.DrawString(Prt_Vr_DGV.Rows(i - 1).Cells(7).Value & Fr_Ft, Ft10, Brushes.Black, 322 + Xx, Dhigh)
                e.Graphics.DrawString(S1, Ft10, Brushes.Black, (330 - GetSize(e, S1, Ft10)) + Xx, Dhigh)
                e.Graphics.DrawString(S3, Ft10, Brushes.Black, (410) - GetSize(e, S3, Ft10) + Xx + 0, Dhigh)

                If i <> DCount Then
                    If S4 = " " Then e.Graphics.DrawLine(Pens.Black, 20 + Xx, Dhigh + 25, 410 + Xx, Dhigh + 25)
                End If
            End If
        Next
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, 225, 20 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 50 + Xx, 225, 50 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 250 + Xx, 225, 250 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 330 + Xx, 225, 330 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 410 + Xx, 225, 410 + Xx, Dhigh + 25)
        e.Graphics.DrawLine(Pens.Black, 20 + Xx, Dhigh + 25, 410 + Xx, Dhigh + 25)
        '#########################
        If StatusA5 = True Then
            Dhigh = Dhigh + 25
            e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 20 + Xx, Dhigh)
            MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 230, 20 + Xx, Dhigh + 25, Ft9)

            e.Graphics.DrawString("Authorized by_____  Received by_____" & Fr_Ft, Ft8, Brushes.Black, 20 + Xx, Dhigh + 60)
            e.Graphics.DrawString(P_Dta_DeliRmk & ", " & P_Dta_DeliCOD & Fr_Ft, Ft11b, Brushes.Black, 20 + Xx, Dhigh + 80)

            e.Graphics.DrawString("End Page", Ft8, Brushes.Black, 20 + Xx, Dhigh + 100)

            e.Graphics.DrawString(P_lbl_1, Ft10, Brushes.Black, 252 + Xx, Dhigh + 30 - 25)
            e.Graphics.DrawString(P_Dta_1, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_1, Ft10)) + Xx, Dhigh + 30 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 30, 410 + Xx, Dhigh + 30)

            e.Graphics.DrawString(P_lbl_2, Ft10, Brushes.Black, 252 + Xx, Dhigh + 60 - 25)
            e.Graphics.DrawString(P_Dta_2, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_2, Ft10)) + Xx, Dhigh + 60 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 60, 410 + Xx, Dhigh + 60)

            e.Graphics.DrawString(P_lbl_5, Ft10, Brushes.Black, 252 + Xx, Dhigh + 90 - 25)
            e.Graphics.DrawString(P_Dta_5, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_5, Ft10)) + Xx, Dhigh + 90 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 90, 410 + Xx, Dhigh + 90)

            e.Graphics.DrawString(P_lbl_6, Ft10, Brushes.Black, 252 + Xx, Dhigh + 120 - 25)
            e.Graphics.DrawString(P_Dta_6, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_6, Ft10)) + Xx, Dhigh + 120 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 120, 410 + Xx, Dhigh + 120)

            e.Graphics.DrawString(P_lbl_10, Ft10, Brushes.Black, 252 + Xx, Dhigh + 150 - 25)
            e.Graphics.DrawString(P_Dta_10, Ft10, Brushes.Black, (410) - (GetSize(e, P_Dta_10, Ft10)) + Xx, Dhigh + 150 - 25)
            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh + 150, 410 + Xx, Dhigh + 150)

            e.Graphics.DrawLine(Pens.Black, 250 + Xx, Dhigh, 250 + Xx, Dhigh + 150)
            e.Graphics.DrawLine(Pens.Black, 330 + Xx, Dhigh, 330 + Xx, Dhigh + 150)
            e.Graphics.DrawLine(Pens.Black, 410 + Xx, Dhigh, 410 + Xx, Dhigh + 150)
        Else
            e.Graphics.DrawString("Page " & (StatusA5Pn / Inch4Line) + 1, Ft8, Brushes.Black, 20 + Xx, Dhigh + 50)
        End If

    End Sub
    Private Sub Inc3Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 85, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 165, 10, DWidth, DHeight)
            End Select
            yy = 110
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            'Vr_Titlte_Slip = "DESCRIPTION                        QUANITY   PRICE  AMOUNT"
            If std_DfSlip3 = False Then 'VouFont
                Yxis += 35 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 293, Yxis, Ft14b, 35)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft14b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 35
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 293, Yxis, Ft10b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft10b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 293, Yxis, Ft9, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft9, Brushes.Black, 55, Yxis)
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
        e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & " : " & C_Address & Fr_Ft, 270, 2, Yxis, Ft8)
        End If

        If C_Ph <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Ph. No. " & " : " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If Temp_x_CrPrintStyle = "Normal" Then
            Yxis += 30
            e.Graphics.DrawString(Vr_Titlte_Slip, Ft8b, Brushes.Black, 0, Yxis - 25)
            e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        End If
        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            Dim Price As String = Prt_Vr_DGV.Rows(i).Cells(3).Value
            Dim Amount As String = Prt_Vr_DGV.Rows(i).Cells(4).Value

            e.Graphics.DrawString(Price, Ft8, Brushes.Black, (265) - (GetSize(e, Price, Ft8) + 45), Yxis)
            e.Graphics.DrawString(Amount, Ft8b, Brushes.Black, (265) - GetSize(e, Amount, Ft8b), Yxis)

            If x_VrOneUnit = 1 Then
                Dim N_ As String = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                If x_3inSlipinNo = 1 And Prt_Vr_DGV.Rows(i).Cells(0).Value.ToString <> "" Then N_ = Prt_Vr_DGV.Rows(i).Cells(0).Value & ". " & Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                e.Graphics.DrawString(N_, Ft8, Brushes.Black, 1, Yxis)
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(2).Value & Fr_Ft, Ft8b, Brushes.Black, 140, Yxis)
            Else

                If Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString = "" Then
                    Dim N_ As String = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                    If x_3inSlipinNo = 1 Then N_ = Prt_Vr_DGV.Rows(i).Cells(0).Value & ". " & Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                    e.Graphics.DrawString(N_, Ft8, Brushes.Black, 1, Yxis)
                Else
                    Dim N_ As String = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft '& " (" & Prt_Vr_DGV.Rows(i).Cells(7).Value & ")" & Fr_Ft
                    'If x_VrInUnitPrice = 1 Then N_ = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                    e.Graphics.DrawString(N_, Ft8b, Brushes.Black, 1, Yxis)
                End If
            End If
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If StatusA5 = True Then

            If Temp_x_CrPrintStyle = "Normal" Then
                Yxis += 10
            End If

            If Temp_x_CrPrintStyle = "Normal" Then
                For Each f In VouFooterList
                    Dim fnt As Font = If(f.Item3, Ft10b, Ft8)
                    If f.Item2 <> "0" Then
                        e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                        e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (265) - GetSize(e, f.Item2, fnt), Yxis)
                        Yxis += 22
                    End If
                Next
            Else
                e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft8, Brushes.Black, 90, Yxis)
                e.Graphics.DrawString(P_Dta_5, Ft10b, Brushes.Black, (265) - GetSize(e, P_lbl_5, Ft10b), Yxis)
                Yxis += 22
            End If
            Yxis += 20
            Yxis += 20 * MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 0, Yxis, Ft8)

            If P_Dta_DeliRmk <> "0" Then
                Yxis += 25
                e.Graphics.DrawString(P_Dta_DeliRmk & Fr_Ft, Ft9b, Brushes.Black, 1, Yxis)
            End If
            If P_Dta_DeliCOD <> "" Then
                Yxis += 25
                e.Graphics.DrawString(P_Dta_DeliCOD & Fr_Ft, Ft9b, Brushes.Black, 1, Yxis)
            End If
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 90, Yxis)
        End If

        'Yxis += 20 * MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 0, Yxis, Ft8)
    End Sub

    Private Sub Inc2Print(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 40, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 80, 10, DWidth, DHeight)
            End Select
            yy = 100
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 33 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 220, Yxis, Ft13b, 33)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft13b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 33
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 220, Yxis, Ft9b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft9b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 220, Yxis, Ft8, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft8, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SPhNo <> "" Then
            MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 30
        End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 25
        End If
        e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & " : " & C_Address & Fr_Ft, 210, 2, Yxis, Ft8)
        End If

        If C_Ph <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Ph. No. " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If Temp_x_CrPrintStyle = "Normal" Then
            Yxis += 30
            e.Graphics.DrawString(Vr_Titlte_Slip2, Ft8b, Brushes.Black, 0, Yxis - 25)
            e.Graphics.DrawLine(Pens.Black, 0, Yxis, 200, Yxis)
        End If

        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5

        For i As Integer = StatusA5Pn To DCount - 1
            Dim Amount As String = Prt_Vr_DGV.Rows(i).Cells(4).Value
            If Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString = "" Then
                Dim N_ As String = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                If x_3inSlipinNo = 1 Then N_ = Prt_Vr_DGV.Rows(i).Cells(0).Value & ". " & Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                e.Graphics.DrawString(N_, Ft8, Brushes.Black, 1, Yxis)
            Else
                Dim N_ As String = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft ' & " (" & Prt_Vr_DGV.Rows(i).Cells(7).Value & ")" & Fr_Ft
                'If x_VrInUnitPrice = 1 Then N_ = Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft
                e.Graphics.DrawString(N_, Ft8b, Brushes.Black, 1, Yxis)
            End If
            e.Graphics.DrawString(Amount, Ft8, Brushes.Black, (190) - GetSize(e, Amount, Ft8), Yxis)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 220, Yxis)
        If StatusA5 = True Then
            Yxis += 10
            If Temp_x_CrPrintStyle = "Normal" Then
                For Each f In VouFooterList
                    Dim fnt As Font = If(f.Item3, Ft10b, Ft8)
                    If f.Item2 <> "0" Then
                        e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                        e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (190) - GetSize(e, f.Item2, fnt), Yxis)
                        Yxis += 22
                    End If
                Next
            Else
                e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft8, Brushes.Black, 45, Yxis)
                e.Graphics.DrawString(P_Dta_5, Ft10b, Brushes.Black, (190) - GetSize(e, P_lbl_5, Ft10b), Yxis)
                Yxis += 22
            End If

            Yxis += 20 * MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 220, 0, Yxis, Ft8)

            If P_Dta_DeliRmk <> "0" Then
                Yxis += 25
                e.Graphics.DrawString(P_Dta_DeliRmk & Fr_Ft, Ft9b, Brushes.Black, 1, Yxis)
            End If
            If P_Dta_DeliCOD <> "" Then
                Yxis += 25
                e.Graphics.DrawString(P_Dta_DeliCOD & Fr_Ft, Ft9b, Brushes.Black, 1, Yxis)
            End If
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 40, Yxis)
        End If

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
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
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
    Public Function MeasureStringWidthCentMultiLine(ByVal e As PrintPageEventArgs, ByVal Str As String, ByVal StrSize As Integer, ByVal x2 As Integer, ByVal stringFont As Font, ByVal yHeight As Integer) As Integer
        Dim stringWidth As Integer = 10000
        Dim PlusYx As Integer = 0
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
            Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
            e.Graphics.TextRenderingHint = Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit
            e.Graphics.DrawString(Str, stringFont, Brushes.Black, xx, x2 + (yHeight * PlusYx))
        Else
            Dim xx As Integer = ((StrSize - (stringSize.Width)) / 2)
            e.Graphics.DrawString(strNew, stringFont, Brushes.Black, xx, x2 + (yHeight * PlusYx))
        End If
        'Dim f As New Font("53Art House", 10)
        'MessageBox.Show(f.Name)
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

#Region "A5 Print Test"
    Private Sub PrintPage_A5(sender As Object, e As PrintPageEventArgs)
        Dim vrType As Integer = 1
        If Temp_x_VrInDis = 1 Then 'Show All
            vrType = 1
        Else
            vrType = 3
        End If
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 785 '+ 15
        Dim bottomSafe As Integer = 10
        '---------------- HEADER ----------------
        Dim Xx As Integer = 96 + x_A5LeftMergin
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + x_A5LeftMergin
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 150 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 150
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)

            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft17b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 200 + Xx, 170)
        e.Graphics.DrawLine(Pens.LightGray, 220 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 220 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 190 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)
        e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 135 + Xx, 235)

        If vrType = 1 Then
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 360 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft10b, Brushes.Black, 430 + Xx, 235) 'လျော့ငွေ
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 501 + Xx, 235)
        Else
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 430 + Xx, 235)
            e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 501 + Xx, 235)
        End If
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 275
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim rowHeight As Integer = 25
        Dim availableHeight As Integer = pageHeight - y

        Dim footerLineH As Integer = 30
        Dim fCount As Integer = If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 0 '120
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 25 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)

                If vrType = 1 Then
                    e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, y)
                End If

                e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)

                e.Graphics.DrawLine(Pens.Black, 30 + Xx, y, 565 + Xx, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
                pageNo += 1
                Return
            End If

            Dim prc, tot, dis, uprice, s4 As String
            prc = Prt_Vr_DGV.Rows(i).Cells(3).Value
            tot = Prt_Vr_DGV.Rows(i).Cells(4).Value
            dis = Prt_Vr_DGV.Rows(i).Cells(5).Value
            uprice = Prt_Vr_DGV.Rows(i).Cells(7).Value
            s4 = Prt_Vr_DGV.Rows(i).Cells(6).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, y + 2)
            If Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString = "" Then
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, y + 2)
            Else
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft10b, Brushes.Black, 70 + Xx, y + 2)
            End If

            If vrType = 1 Then 'Show All
                e.Graphics.DrawString(prc, Ft10, Brushes.Black, (420 - GetSize(e, prc, Ft10)) + Xx, y + 2)
                e.Graphics.DrawString(dis, Ft10, Brushes.Black, (490 - GetSize(e, dis, Ft10)) + Xx, y + 2)
            Else
                e.Graphics.DrawString(prc, Ft10, Brushes.Black, (490 - GetSize(e, prc, Ft10)) + Xx, y + 2)
            End If
            e.Graphics.DrawString(tot, Ft10b, Brushes.Black, (565) - GetSize(e, tot, Ft10b) + Xx + 3, y + 2)
            If x_A5LineHide = 0 And s4 = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y + 25, 565 + Xx, y + 25)
            y += 25 'neededH
            UsingHight += 25
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 30)
        If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 30)
        Dim UpperFt As Integer = y + 5

        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
            pageNo += 1
            'Line
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)
            If vrType = 1 Then
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, y)
            End If
            e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)

            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)
            e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y, 565 + Xx, y) 'One
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, UpperFt)
        End If
        '---------------- FOOTER (BOTTOM ALIGNED) ----------------
        Dim fy As Integer = UpperFt
        If vrType = 1 Then
            e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, UpperFt)
        End If
        e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, UpperFt, 565 + Xx, UpperFt) 'three
        If Temp_x_CrPrintStyle = "Normal" Then
            For Each f In VouFooterList
                Dim fnt As Font = If(f.Item3, Ft13b, Ft11)
                e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft11, Brushes.Black, 355 + Xx, fy + 5)
                e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (565 - GetSize(e, f.Item2, fnt)) + Xx, fy + 5)
                fy += footerLineH
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, fy, 565 + Xx, fy)
                'End If
            Next
        Else
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft11, Brushes.Black, 355 + Xx, fy + 5)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (565 - GetSize(e, P_Dta_5, Ft12b)) + Xx, fy + 5)
            fy += footerLineH
            e.Graphics.DrawLine(Pens.Black, 350 + Xx, fy, 565 + Xx, fy)
        End If

        e.Graphics.DrawLine(Pens.Black, 350 + Xx, UpperFt, 350 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, fy)
        '-------------------------------------------------
        ' CASHIER / REMARK / SIGN
        e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, UpperFt + 10)
        MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + Xx, UpperFt + 30, Ft9b)

        If x_A5SignHide = 0 Then
            e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, UpperFt + 80)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + Xx, UpperFt + 105)
        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub PrintPage_A5OneUnit(sender As Object, e As PrintPageEventArgs)
        Dim vrType As Integer = 1
        If Temp_x_VrInDis = 1 Then 'Show All
            vrType = 1
        Else
            vrType = 3
        End If
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 785 '+ 15
        Dim bottomSafe As Integer = 10
        '---------------- HEADER ----------------
        Dim Xx As Integer = 96 + x_A5LeftMergin
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + x_A5LeftMergin
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 150 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 150
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)

            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft17b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawString("Ph.", Ft9, Brushes.Black, 200 + Xx, 170)
        e.Graphics.DrawLine(Pens.LightGray, 220 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft9, Brushes.Black, 220 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 190 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)
        e.Graphics.DrawString(Vr_Title_Description, Ft10b, Brushes.Black, 135 + Xx, 235)

        If vrType = 1 Then
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft9b, Brushes.Black, 280 + Xx, 237)
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 360 + Xx, 235)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft10b, Brushes.Black, 430 + Xx, 235) 'လျော့ငွေ
        Else
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft9b, Brushes.Black, 350 + Xx, 237)
            e.Graphics.DrawString(Vr_Title_Price, Ft10b, Brushes.Black, 430 + Xx, 235)

        End If
        e.Graphics.DrawString(Vr_Titlte_Total, Ft10b, Brushes.Black, 501 + Xx, 235)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 275
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim rowHeight As Integer = 25
        Dim availableHeight As Integer = pageHeight - y

        Dim footerLineH As Integer = 30
        Dim fCount As Integer = If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 0 '120
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 25 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)

                If vrType = 1 Then
                    e.Graphics.DrawLine(Pens.Black, 280 + Xx, 225, 280 + Xx, y)
                End If
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)

                e.Graphics.DrawLine(Pens.Black, 30 + Xx, y, 565 + Xx, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
                pageNo += 1
                Return
            End If

            Dim prc, tot, dis, uprice, s4 As String
            prc = Prt_Vr_DGV.Rows(i).Cells(3).Value
            tot = Prt_Vr_DGV.Rows(i).Cells(4).Value
            dis = Prt_Vr_DGV.Rows(i).Cells(5).Value
            uprice = Prt_Vr_DGV.Rows(i).Cells(2).Value
            s4 = Prt_Vr_DGV.Rows(i).Cells(6).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, y + 2)
            'If Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString = "" Then
            '    e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, y + 2)
            'Else
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft10, Brushes.Black, 70 + Xx, y + 2)
            'End If

            If vrType = 1 Then 'Show All
                e.Graphics.DrawString(uprice, Ft10, Brushes.Black, 283 + Xx, y + 2)
                e.Graphics.DrawString(prc, Ft10, Brushes.Black, (420 - GetSize(e, prc, Ft10)) + Xx, y + 2)
                e.Graphics.DrawString(dis, Ft10, Brushes.Black, (490 - GetSize(e, dis, Ft10)) + Xx, y + 2)
            Else
                e.Graphics.DrawString(uprice, Ft10, Brushes.Black, 353 + Xx, y + 2)
                e.Graphics.DrawString(prc, Ft10, Brushes.Black, (490 - GetSize(e, prc, Ft10)) + Xx, y + 2)
            End If
            e.Graphics.DrawString(tot, Ft10b, Brushes.Black, (565) - GetSize(e, tot, Ft10b) + Xx + 3, y + 2)
            If x_A5LineHide = 0 And s4 = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y + 25, 565 + Xx, y + 25)
            y += 25 'neededH
            UsingHight += 25
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 30)
        If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 30)
        Dim UpperFt As Integer = y + 5

        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
            pageNo += 1
            'Line
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)
            If vrType = 1 Then
                e.Graphics.DrawLine(Pens.Black, 280 + Xx, 225, 280 + Xx, y)
            End If
            e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)

            e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y, 565 + Xx, y) 'One
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, UpperFt)
        End If
        '---------------- FOOTER (BOTTOM ALIGNED) ----------------
        Dim fy As Integer = UpperFt
        If vrType = 1 Then
            e.Graphics.DrawLine(Pens.Black, 280 + Xx, 225, 280 + Xx, UpperFt)
        End If
        e.Graphics.DrawLine(Pens.Black, 350 + Xx, 225, 350 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 420 + Xx, 225, 420 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, UpperFt, 565 + Xx, UpperFt)
        If Temp_x_CrPrintStyle = "Normal" Then
            For Each f In VouFooterList
                Dim fnt As Font = If(f.Item3, Ft13b, Ft11)
                e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft11, Brushes.Black, 355 + Xx, fy + 5)
                e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (565 - GetSize(e, f.Item2, fnt)) + Xx, fy + 5)
                fy += footerLineH
                e.Graphics.DrawLine(Pens.Black, 350 + Xx, fy, 565 + Xx, fy)
                'End If
            Next
        Else
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft11, Brushes.Black, 355 + Xx, fy + 5)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (565 - GetSize(e, P_Dta_5, Ft12b)) + Xx, fy + 5)
            fy += footerLineH
            e.Graphics.DrawLine(Pens.Black, 350 + Xx, fy, 565 + Xx, fy)
        End If

        ' e.Graphics.DrawLine(Pens.Black, 280 + Xx, UpperFt, 280 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 350 + Xx, UpperFt, 350 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, fy)
        '-------------------------------------------------
        ' CASHIER / REMARK / SIGN
        e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 30 + Xx, UpperFt + 10)
        MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + Xx, UpperFt + 30, Ft9b)

        If x_A5SignHide = 0 Then
            e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, UpperFt + 80)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + Xx, UpperFt + 105)
        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Function SafeStr(v As Object) As String
        If v Is Nothing OrElse v Is DBNull.Value Then
            Return ""
        End If
        Return v.ToString()
    End Function
#End Region
#Region "A4 Print Test"
    Private Sub PrintPage_A4(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim vrType As Integer = 1
        'End If
        If Temp_x_VrInDis = 1 Then 'Show All
            vrType = 1
        Else
            vrType = 3
        End If
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 1099
        Dim bottomSafe As Integer = 5
        '---------------- HEADER ----------------
        Dim Xx As Integer = x_A4RightMergin
        Dim xAdj As Integer = x_A5LeftMergin
        'Dim yy As Integer = 110
        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width
            Dim iHeight As Integer = A4img_vr.Height
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 740 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 740
            End If
            If iHeight < 175 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 175
            End If
            Dim dvi As Integer = (x_A5LeftMergin / 2)
            e.Graphics.DrawImage(A4img_vr, 25 + dvi, 10, DWidth, DHeight)
        Else
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990 + (xAdj / 2), 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990 + (xAdj / 2), 80, Ft16b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990 + (xAdj / 2), 115, Ft14b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990 + (xAdj / 2), 150, Ft11b)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 185, 805 - Xx + xAdj, 185)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 186, 805 - Xx + xAdj, 186)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25 + xAdj, 235)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585 + xAdj, 195)

        e.Graphics.DrawString("Ph.", Ft11, Brushes.Black, 540 + xAdj, 235)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 250, 805 - Xx, 250)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft11, Brushes.Black, 585 + xAdj, 230)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 215, 270 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355 + xAdj, 215, 525 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 215, 805 - Xx + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 250, 525 + xAdj, 250)
        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355 + xAdj, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 195)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 230)

        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        e.Graphics.FillRectangle(Brushes.LightGray, 26 + xAdj, 261, (805 - Xx) - 27, 48)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35 + xAdj, 270)
        e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 205 + xAdj, 270)

        If vrType = 1 Then
            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 550 - (Xx / 2) + xAdj, 270)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft11b, Brushes.Black, 635 - (Xx / 2) + xAdj, 270) 'လျော့ငွေ
        Else
            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 630 - (Xx / 2) + xAdj, 270)
        End If
        e.Graphics.DrawString(Vr_Titlte_Total, Ft11b, Brushes.Black, 728 - (Xx / 2) + xAdj, 270)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 312
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim footerLineH As Integer = 35
        Dim fCount As Integer = If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 5   ' cashier + remark + sign
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH
        Dim availableHeight As Integer = pageHeight - y

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 30 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

                If vrType = 1 Then
                    e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, y)
                    e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y)
                    e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
                Else
                    e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y)
                    e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
                End If

                e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
                pageNo += 1
                Return
            End If

            Dim prc, tot, dis, uprice, s4 As String
            prc = Prt_Vr_DGV.Rows(i).Cells(3).Value
            tot = Prt_Vr_DGV.Rows(i).Cells(4).Value
            dis = Prt_Vr_DGV.Rows(i).Cells(5).Value
            uprice = Prt_Vr_DGV.Rows(i).Cells(7).Value
            s4 = Prt_Vr_DGV.Rows(i).Cells(6).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft11, Brushes.Black, 28 + xAdj, y)
            If Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString = "" Then
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft11, Brushes.Black, 73 + xAdj, y)
            Else
                e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft11b, Brushes.Black, 73 + xAdj, y)
            End If
            If vrType = 1 Then 'Show All
                e.Graphics.DrawString(prc, Ft11, Brushes.Black, (585 + xAdj - GetSize(e, prc, Ft11)), y)
                e.Graphics.DrawString(dis, Ft11, Brushes.Black, ((715 - Xx + xAdj) - GetSize(e, dis, Ft11)), y)
            Else
                e.Graphics.DrawString(prc, Ft11, Brushes.Black, ((715 - Xx + xAdj) - GetSize(e, prc, Ft11)), y)
            End If
            e.Graphics.DrawString(tot, Ft11b, Brushes.Black, (803 - Xx + xAdj) - GetSize(e, tot, Ft11b) + 3, y)
            If x_A5LineHide = 0 And s4 = " " Then e.Graphics.DrawLine(Pens.Gray, 25 + xAdj, y + 28, 805 - Xx + xAdj, y + 28) 'And i <> Prt_Vr_DGV.RowCount - 2 
            y += 30
            UsingHight += 30
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 35)
        If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 35)
        Dim UpperFt As Integer = y + 5
        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
            pageNo += 1
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)
            If vrType = 1 Then
                e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
            Else
                e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
            End If
            e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, UpperFt)
        End If

        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, UpperFt, 805 - Xx + xAdj, UpperFt)

        If vrType = 1 Then
            e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, UpperFt)
        Else
            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, UpperFt)
        End If

        If Temp_x_CrPrintStyle = "Normal" Then
            For Each f In VouFooterList
                Dim fnt As Font = If(f.Item3, Ft13b, Ft11)
                If f.Item2 <> "0" Then
                    e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft11, Brushes.Black, 500 + xAdj, fy + 5)
                    e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (803 - Xx + xAdj) - GetSize(e, f.Item2, fnt), fy + 5)
                    fy += footerLineH
                    e.Graphics.DrawLine(Pens.Black, 495 + xAdj, fy, 805 - Xx + xAdj, fy)
                End If
            Next
        Else
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft11, Brushes.Black, 500 + xAdj, fy + 5)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (805 - Xx + xAdj) - GetSize(e, P_Dta_5, Ft12b), fy + 5)
            fy += footerLineH
            e.Graphics.DrawLine(Pens.Black, 495 + xAdj, fy, 805 - Xx + xAdj, fy)
        End If
        e.Graphics.DrawLine(Pens.Black, 495 + xAdj, UpperFt, 495 + xAdj, fy) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
        e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, fy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, fy)

        e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 30 + xAdj, UpperFt + 10)
        MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + xAdj, UpperFt + 30, Ft9b)
        If P_Dta_DeliCOD <> "" Then
            e.Graphics.DrawString(P_Dta_DeliRmk & ", " & P_Dta_DeliCOD & Fr_Ft, Ft9b, Brushes.Black, 30 + xAdj, UpperFt + 80)
        Else
            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + xAdj, UpperFt + 80)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + xAdj, UpperFt + 105)

        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub PrintPage_A4_UnitOne(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim vrType As Integer = 1
        If Temp_x_VrInDis = 1 Then 'Show All
            vrType = 1
        Else
            vrType = 3
        End If
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 1099
        Dim bottomSafe As Integer = 5
        '---------------- HEADER ----------------
        Dim Xx As Integer = x_A4RightMergin
        Dim xAdj As Integer = x_A5LeftMergin
        'Dim yy As Integer = 110
        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width
            Dim iHeight As Integer = A4img_vr.Height
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 740 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 740
            End If
            If iHeight < 175 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 175
            End If
            Dim dvi As Integer = (x_A5LeftMergin / 2)
            e.Graphics.DrawImage(A4img_vr, 25 + dvi, 10, DWidth, DHeight)
        Else
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990 + (xAdj / 2), 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990 + (xAdj / 2), 80, Ft16b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990 + (xAdj / 2), 115, Ft14b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990 + (xAdj / 2), 150, Ft11b)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 185, 805 - Xx + xAdj, 185)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 186, 805 - Xx + xAdj, 186)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25 + xAdj, 235)
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585 + xAdj, 195)

        e.Graphics.DrawString("Ph.", Ft11, Brushes.Black, 540 + xAdj, 235)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 250, 805 - Xx, 250)
        e.Graphics.DrawString(C_Ph & Fr_Ft, Ft11, Brushes.Black, 585 + xAdj, 230)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 215, 270 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355 + xAdj, 215, 525 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 215, 805 - Xx + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 250, 525 + xAdj, 250)
        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355 + xAdj, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 195)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 230)

        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        e.Graphics.FillRectangle(Brushes.LightGray, 26 + xAdj, 261, (805 - Xx) - 27, 48)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35 + xAdj, 270)
        e.Graphics.DrawString(Vr_Title_Description, Ft11b, Brushes.Black, 205 + xAdj, 270)

        If vrType = 1 Then
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 405 + xAdj, 270) 'ဈေး
            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 530 - (Xx / 2) + xAdj, 270)
            e.Graphics.DrawString(Vr_Title_Dis_A4A5, Ft11b, Brushes.Black, 620 - (Xx / 2) + xAdj, 270) 'လျော့ငွေ
        ElseIf vrType = 3 Then
            e.Graphics.DrawString(Vr_Title_Qty_A5, Ft11b, Brushes.Black, 518 - (Xx / 2) + xAdj, 270) 'ဈေး
            e.Graphics.DrawString(Vr_Title_Price, Ft11b, Brushes.Black, 620 - (Xx / 2) + xAdj, 270)
        End If
        e.Graphics.DrawString(Vr_Titlte_Total, Ft11b, Brushes.Black, 720 - (Xx / 2) + xAdj, 270)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 312
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim footerLineH As Integer = 35
        Dim fCount As Integer = If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 5   ' cashier + remark + sign
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH
        Dim availableHeight As Integer = pageHeight - y

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 30 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

                If vrType = 1 Then
                    e.Graphics.DrawLine(Pens.Black, 400 + xAdj, 260, 400 + xAdj, y)
                End If

                e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, y) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
                e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
                e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)

                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
                pageNo += 1
                Return
            End If

            Dim prc, tot, dis, uprice, s4 As String
            prc = Prt_Vr_DGV.Rows(i).Cells(3).Value
            tot = Prt_Vr_DGV.Rows(i).Cells(4).Value
            dis = Prt_Vr_DGV.Rows(i).Cells(5).Value
            uprice = Prt_Vr_DGV.Rows(i).Cells(2).Value
            s4 = Prt_Vr_DGV.Rows(i).Cells(6).Value
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft11, Brushes.Black, 28 + xAdj, y)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft11, Brushes.Black, 73 + xAdj, y)

            If vrType = 1 Then 'Show All
                e.Graphics.DrawString(uprice & Fr_Ft, Ft11, Brushes.Black, 405 + xAdj, y)
                e.Graphics.DrawString(prc, Ft11, Brushes.Black, (585 + xAdj - GetSize(e, prc, Ft11)), y)
                e.Graphics.DrawString(dis, Ft11, Brushes.Black, ((715 - Xx + xAdj) - GetSize(e, dis, Ft11)), y)

            ElseIf vrType = 3 Then 'Both Hide
                e.Graphics.DrawString(uprice & Fr_Ft, Ft11, Brushes.Black, 500 + xAdj, y)
                e.Graphics.DrawString(prc, Ft11, Brushes.Black, ((715 - Xx + xAdj) - GetSize(e, prc, Ft11)), y)
            End If
            e.Graphics.DrawString(tot, Ft11b, Brushes.Black, (803 - Xx + xAdj) - GetSize(e, tot, Ft11b) + 3, y)
            If x_A5LineHide = 0 And s4 = " " Then e.Graphics.DrawLine(Pens.Gray, 25 + xAdj, y + 28, 805 - Xx + xAdj, y + 28) 'And i <> Prt_Vr_DGV.RowCount - 2
            y += 30
            UsingHight += 30
            i += 1
        End While
        CurrentRow = i

        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 35)
        If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 35)
        Dim UpperFt As Integer = y + 5
        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
            pageNo += 1
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)
            If vrType = 1 Then
                e.Graphics.DrawLine(Pens.Black, 400 + xAdj, 260, 400 + xAdj, y)
            End If
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)

            e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, y) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, y) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
            e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)

            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, UpperFt)
        End If

        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, UpperFt, 805 - Xx + xAdj, UpperFt)
        If vrType = 1 Then
            e.Graphics.DrawLine(Pens.Black, 400 + xAdj, 260, 400 + xAdj, UpperFt)
        End If

        If Temp_x_CrPrintStyle = "Normal" Then
            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, UpperFt)
            For Each f In VouFooterList
                Dim fnt As Font = If(f.Item3, Ft13b, Ft11)
                If f.Item2 <> "0" Then
                    e.Graphics.DrawString(f.Item1 & Fr_Ft, Ft11, Brushes.Black, 498 + xAdj, fy + 5)
                    e.Graphics.DrawString(f.Item2, fnt, Brushes.Black, (803 - Xx + xAdj) - GetSize(e, f.Item2, fnt), fy + 5)
                    fy += footerLineH
                    e.Graphics.DrawLine(Pens.Black, 495 + xAdj, fy, 805 - Xx + xAdj, fy)
                End If
            Next
            e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, fy)

        Else
            e.Graphics.DrawString(P_lbl_5 & Fr_Ft, Ft11, Brushes.Black, 588 + xAdj, fy + 5)
            e.Graphics.DrawString(P_Dta_5, Ft12b, Brushes.Black, (805 - Xx + xAdj) - GetSize(e, P_Dta_5, Ft12b), fy + 5)
            fy += footerLineH
            e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, fy)

            e.Graphics.DrawLine(Pens.Black, 585 + xAdj, fy, 805 - Xx + xAdj, fy)
        End If

        'e.Graphics.DrawLine(Pens.Black, 495 + xAdj, 260, 495 + xAdj, fy) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
        'e.Graphics.DrawLine(Pens.Black, 585 + xAdj, 260, 585 + xAdj, fy) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
        e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, fy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, fy)

        e.Graphics.DrawString(Vr_Banner_Cashier & ": " & V_Chashier & Fr_Ft, Ft9b, Brushes.Black, 30 + xAdj, UpperFt + 10)
        MeasureStringWidthMenu(e, x_SRemark & Fr_Ft, 280, 30 + xAdj, UpperFt + 30, Ft9b)
        If P_Dta_DeliCOD <> "" Then
            e.Graphics.DrawString(P_Dta_DeliRmk & ", " & P_Dta_DeliCOD & Fr_Ft, Ft9b, Brushes.Black, 30 + xAdj, UpperFt + 80)
        Else
            If x_A5SignHide = 0 Then e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + xAdj, UpperFt + 80)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + xAdj, UpperFt + 105)

        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
#End Region
    Private Sub PrintPage_A5_CreditPaid(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 785 '+ 15
        Dim bottomSafe As Integer = 10
        '---------------- HEADER ----------------
        Dim Xx As Integer = 96 + x_A5LeftMergin
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + x_A5LeftMergin
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 150 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 150
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)

            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft17b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft9, Brushes.Black, 365 + Xx, 168)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString("Remark", Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)
        e.Graphics.DrawString(V_VrNo, Ft9, Brushes.Black, 430 + Xx, 167)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 355 + Xx, 185)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)

        e.Graphics.DrawString(vr_Title_No, Ft10b, Brushes.Black, 35 + Xx, 235)
        e.Graphics.DrawString("ဘားကုတ်နှင့် ပစ္စည်းအမည် ", Ft10b, Brushes.Black, 200 + Xx, 235)
        e.Graphics.DrawString("အရေအတွက် ", Ft10b, Brushes.Black, 490 + Xx, 235)

        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 275
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim rowHeight As Integer = 25
        Dim availableHeight As Integer = pageHeight - y

        Dim footerLineH As Integer = 30
        Dim fCount As Integer = 1 ' If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 0 '120
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 25 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)

                e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)

                e.Graphics.DrawLine(Pens.Black, 30 + Xx, y, 565 + Xx, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
                pageNo += 1
                Return
            End If
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, y + 2)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value.ToString, Ft10, Brushes.Black, 70 + Xx, y + 2)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString & " ", Ft10, Brushes.Black, (565) - GetSize(e, Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString & " ", Ft10) + Xx + 3, y + 2)
            If x_A5LineHide = 0 And Prt_Vr_DGV.Rows(i).Cells(6).Value.ToString = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y + 25, 565 + Xx, y + 25)
            y += 25 'neededH
            UsingHight += 25
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 30)
        'If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 30)
        Dim UpperFt As Integer = y + 5

        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
            pageNo += 1

            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)

            e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)
            e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y, 565 + Xx, y) 'One
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, UpperFt)
        End If
        '---------------- FOOTER (BOTTOM ALIGNED) ----------------
        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, UpperFt)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, UpperFt, 565 + Xx, UpperFt) 'three

        e.Graphics.DrawLine(Pens.Black, 350 + Xx, UpperFt, 350 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 490 + Xx, 225, 490 + Xx, fy)
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, fy)
        '-------------------------------------------------P_Dta_Qty
        MeasureStringWidthMenu(e, P_Dta_Qty & Fr_Ft, 280, 30 + Xx, UpperFt + 30, Ft9b)
        If x_A5SignHide = 0 Then
            e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, UpperFt + 80)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + Xx, UpperFt + 105)
        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub PrintPage_A4_CreditPaid(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)

        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 1099
        Dim bottomSafe As Integer = 5
        '---------------- HEADER ----------------
        Dim Xx As Integer = x_A4RightMergin
        Dim xAdj As Integer = x_A5LeftMergin

        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width
            Dim iHeight As Integer = A4img_vr.Height
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 740 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 740
            End If
            If iHeight < 175 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 175
            End If
            Dim dvi As Integer = (x_A5LeftMergin / 2)
            e.Graphics.DrawImage(A4img_vr, 25 + dvi, 10, DWidth, DHeight)
        Else
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990 + (xAdj / 2), 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990 + (xAdj / 2), 80, Ft16b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990 + (xAdj / 2), 115, Ft14b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990 + (xAdj / 2), 150, Ft11b)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 185, 805 - Xx + xAdj, 185)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 186, 805 - Xx + xAdj, 186)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Vr, Ft11, Brushes.Black, 275 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540 + xAdj, 200)
        e.Graphics.DrawString("Remark", Ft11, Brushes.Black, 25 + xAdj, 235) 'Vr_Banner_Addr
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585 + xAdj, 195)

        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 215, 270 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 355 + xAdj, 215, 525 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 215, 805 - Xx + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 250, 805 - Xx, 250) '525 + xAdj, 250)

        e.Graphics.DrawString(V_VrNo, Ft11, Brushes.Black, 355 + xAdj, 195)
        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 195)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 230)

        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        e.Graphics.FillRectangle(Brushes.LightGray, 26 + xAdj, 261, (805 - Xx) - 27, 48)
        e.Graphics.DrawString(vr_Title_No, Ft11b, Brushes.Black, 35 + xAdj, 270)
        e.Graphics.DrawString("ဘားကုတ်နှင့် ပစ္စည်းအမည် ", Ft11b, Brushes.Black, 250 + xAdj, 270)
        e.Graphics.DrawString("အရေအတွက် ", Ft11b, Brushes.Black, 700 - (Xx / 2) + xAdj, 270)

        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 312
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim footerLineH As Integer = 35
        Dim fCount As Integer = 1 ' If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 5
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH
        Dim availableHeight As Integer = pageHeight - y

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 30 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

                e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)

                e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
                pageNo += 1
                Return
            End If

            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft11, Brushes.Black, 28 + xAdj, y)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft11, Brushes.Black, 73 + xAdj, y)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString & " ", Ft11, Brushes.Black, (803 - Xx + xAdj) - GetSize(e, Prt_Vr_DGV.Rows(i).Cells(2).Value.ToString & " ", Ft11) + 3, y)

            If x_A5LineHide = 0 And Prt_Vr_DGV.Rows(i).Cells(6).Value.ToString = " " Then e.Graphics.DrawLine(Pens.Gray, 25 + xAdj, y + 28, 805 - Xx + xAdj, y + 28) ' And i <> Prt_Vr_DGV.RowCount - 2
            y += 30
            UsingHight += 30
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 35)
        If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 35)
        Dim UpperFt As Integer = y + 5
        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
            pageNo += 1
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

            e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, UpperFt)
        End If

        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, UpperFt, 805 - Xx + xAdj, UpperFt)

        e.Graphics.DrawLine(Pens.Black, 495 + xAdj, UpperFt, 495 + xAdj, fy) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
        e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, fy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, fy)
        MeasureStringWidthMenu(e, P_Dta_Qty & Fr_Ft, 280, 30 + xAdj, UpperFt + 30, Ft9b)
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + xAdj, UpperFt + 105)

        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub Inc3Print_CreditPaid(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 85, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 165, 10, DWidth, DHeight)
            End Select
            yy = 110
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            'Vr_Titlte_Slip = "DESCRIPTION                        QUANITY   PRICE  AMOUNT"
            If std_DfSlip3 = False Then 'VouFont
                Yxis += 35 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 293, Yxis, Ft14b, 35)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft14b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 35
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 293, Yxis, Ft10b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft10b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If

        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 293, Yxis, Ft9, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft9, Brushes.Black, 55, Yxis)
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

        e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, "Remark : " & C_Address & Fr_Ft, 270, 2, Yxis, Ft8)
        End If

        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        'If Temp_x_CrPrintStyle = "Normal" Then
        Yxis += 30
        '"DESCRIPTION                           QUANITY  PRICE  AMOUNT"
        e.Graphics.DrawString("    ဘားကုတ်နှင့် ပစ္စည်းအမည်                           အရေအတွက် ", Ft8b, Brushes.Black, 0, Yxis - 25)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        'End If
        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft, Ft8, Brushes.Black, 1, Yxis)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(2).Value & Fr_Ft, Ft8b, Brushes.Black, (265) - GetSize(e, Prt_Vr_DGV.Rows(i).Cells(2).Value & Fr_Ft, Ft8b), Yxis)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If StatusA5 = True Then
            'Yxis += 20
            Yxis += 20 * MeasureStringWidthMenu(e, P_Dta_Qty & Fr_Ft, 280, 0, Yxis, Ft8)
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 90, Yxis)
        End If
    End Sub
    Private Sub Inc2Print_CreditPaid(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 40, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 80, 10, DWidth, DHeight)
            End Select
            yy = 100
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 33 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 220, Yxis, Ft13b, 33)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft13b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 33
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 220, Yxis, Ft9b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft9b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 220, Yxis, Ft8, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft8, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SPhNo <> "" Then
            MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 30
        End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 25
        End If
        e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, "Remark : " & C_Address & Fr_Ft, 210, 2, Yxis, Ft8)
        End If

        'If C_Ph <> "" Then
        '    Yxis += 25
        '    e.Graphics.DrawString("Ph. No. " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        'End If

        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        Yxis += 30
        '"DESCRIPTION                      AMOUNT"
        '"           ပစ္စည်းများ          အရေအတွက်"
        e.Graphics.DrawString("           ပစ္စည်းများ          အရေအတွက် ", Ft8b, Brushes.Black, 0, Yxis - 25)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 200, Yxis)
        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value & Fr_Ft, Ft8, Brushes.Black, 1, Yxis)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(2).Value & Fr_Ft, Ft8b, Brushes.Black, (190) - GetSize(e, Prt_Vr_DGV.Rows(i).Cells(2).Value & Fr_Ft, Ft8b), Yxis)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 220, Yxis)
        If StatusA5 = True Then
            Yxis += 5
            Yxis += 20 * MeasureStringWidthMenu(e, P_Dta_Qty & Fr_Ft, 220, 0, Yxis, Ft8)
        Else
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 40, Yxis)
        End If

    End Sub

    Private Sub PrintPage_A4_Empty(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 1099
        Dim bottomSafe As Integer = 5
        '---------------- HEADER ----------------
        Dim Xx As Integer = x_A4RightMergin
        Dim xAdj As Integer = x_A5LeftMergin

        If A4img_vrStd = True Then
            Dim iWith As Integer = A4img_vr.Width
            Dim iHeight As Integer = A4img_vr.Height
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 740 Then
                DWidth = A4img_vr.Width
            Else
                DWidth = 740
            End If
            If iHeight < 175 Then
                DHeight = A4img_vr.Height
            Else
                DHeight = 175
            End If
            Dim dvi As Integer = (x_A5LeftMergin / 2)
            e.Graphics.DrawImage(A4img_vr, 25 + dvi, 10, DWidth, DHeight)
        Else
            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 990 + (xAdj / 2), 20, Ft25b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 990 + (xAdj / 2), 80, Ft16b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 990 + (xAdj / 2), 115, Ft14b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 990 + (xAdj / 2), 150, Ft11b)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 185, 805 - Xx + xAdj, 185)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 186, 805 - Xx + xAdj, 186)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft11, Brushes.Black, 25 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft11, Brushes.Black, 540 + xAdj, 200)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft11, Brushes.Black, 25 + xAdj, 235) 'Vr_Banner_Addr
        e.Graphics.DrawString(V_DTime, Ft11, Brushes.Black, 585 + xAdj, 195)

        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 215, 520 + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 585 + xAdj, 215, 805 - Xx + xAdj, 215)
        e.Graphics.DrawLine(Pens.LightGray, 85 + xAdj, 250, 805 - Xx, 250) '525 + xAdj, 250)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 195)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft11, Brushes.Black, 85 + xAdj, 230)

        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        e.Graphics.FillRectangle(Brushes.LightGray, 26 + xAdj, 261, (805 - Xx) - 27, 48)
        e.Graphics.DrawString("NO.", Ft11b, Brushes.Black, 35 + xAdj, 270)
        e.Graphics.DrawString("DESCRIPTION ", Ft11b, Brushes.Black, 380 + xAdj, 270)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 805 - Xx + xAdj, 260)
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 310, 805 - Xx + xAdj, 310)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 312
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim footerLineH As Integer = 35
        Dim fCount As Integer = 1 ' If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 5
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH
        Dim availableHeight As Integer = pageHeight - y

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 30 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

                e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
                e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
                pageNo += 1
                Return
            End If

            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft11, Brushes.Black, 28 + xAdj, y)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value, Ft11, Brushes.Black, 73 + xAdj, y)

            If x_A5LineHide = 0 And Prt_Vr_DGV.Rows(i).Cells(6).Value = " " Then e.Graphics.DrawLine(Pens.Gray, 25 + xAdj, y + 28, 805 - Xx + xAdj, y + 28) 'And i <> Prt_Vr_DGV.RowCount - 2
            y += 30
            UsingHight += 30
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 35)
        'If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 35)
        Dim UpperFt As Integer = y + 5
        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 300 + Xx + xAdj, y + 5)
            pageNo += 1
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, y)

            'e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, y)
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, y, 805 - Xx + xAdj, y)
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 25 + xAdj, 260, 25 + xAdj, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 70 + xAdj, 260, 70 + xAdj, UpperFt)
        End If

        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 25 + xAdj, UpperFt, 805 - Xx + xAdj, UpperFt)

        e.Graphics.DrawLine(Pens.Black, 495 + xAdj, UpperFt, 495 + xAdj, fy) ' အောက်ဆုံးထိဆွဲတဲ့ ၃ ကြောင်း
        'e.Graphics.DrawLine(Pens.Black, 715 - Xx + xAdj, 260, 715 - Xx + xAdj, fy)
        e.Graphics.DrawLine(Pens.Black, 805 - Xx + xAdj, 260, 805 - Xx + xAdj, fy)
        'MeasureStringWidthMenu(e, P_Dta_Qty & Fr_Ft, 280, 30 + xAdj, UpperFt + 30, Ft9b)
        If x_A5SignHide = 0 Then
            e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + xAdj, UpperFt + 60)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + xAdj, UpperFt + 105)

        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub PrintPage_A5_Empty(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        g.PageUnit = GraphicsUnit.Display  ' Default pixel unit
        g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim pageWidth As Integer = 580
        Dim pageHeight As Integer = 785 '+ 15
        Dim bottomSafe As Integer = 10
        '---------------- HEADER ----------------
        Dim Xx As Integer = 96 + x_A5LeftMergin
        Dim Hildr As Integer = 96 + (x_A5LeftMergin)
        If x_A5Middle = 0 Then
            Hildr = -55 + (x_A5LeftMergin)
            Xx = -20 + x_A5LeftMergin
        End If
        If A5img_vrStd = True Then
            Dim iWith As Integer = A5img_vr.Width '760
            Dim iHeight As Integer = A5img_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 535 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 535
            End If
            If iHeight < 150 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 150
            End If
            e.Graphics.DrawImage(A5img_vr, 30 + Xx, 10, DWidth, DHeight)
        Else
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 155, 565 + Xx, 155)
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 156, 565 + Xx, 156)

            MeasureStringWidthCentA5(e, x_SName & Fr_Ft, 580 + 51 + 260 + Hildr, 45, Ft17b)
            MeasureStringWidthCentA5(e, x_SType & Fr_Ft, 580 + 51 + 260 + Hildr, 80, Ft12b)
            MeasureStringWidthCentA5(e, x_SAddress & Fr_Ft, 580 + 51 + 260 + Hildr, 105, Ft10b)
            MeasureStringWidthCentA5(e, x_SPhNo & Fr_Ft, 580 + 51 + 260 + Hildr, 130, Ft9b)
        End If

        e.Graphics.DrawString(Vr_Banner_Name, Ft9, Brushes.Black, 30 + Xx, 170)

        e.Graphics.DrawString(V_DTime, Ft9, Brushes.Black, 430 + Xx, 192 + 5)
        e.Graphics.DrawString(Vr_Banner_Addr, Ft9, Brushes.Black, 30 + Xx, 200)
        e.Graphics.DrawString(Vr_Banner_Date, Ft9, Brushes.Black, 365 + Xx, 200)

        e.Graphics.DrawString(C_Name & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 167)
        e.Graphics.DrawString(C_Address & Fr_Ft, Ft9, Brushes.Black, 75 + Xx, 197)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 185, 565 + Xx, 185)

        e.Graphics.DrawLine(Pens.LightGray, 75 + Xx, 210 + 5, 355 + Xx, 215)
        e.Graphics.DrawLine(Pens.LightGray, 430 + Xx, 210 + 5, 565 + Xx, 215)
        e.Graphics.FillRectangle(Brushes.LightGray, 30 + Xx, 225 + 1, (535), 50 - 2)
        e.Graphics.DrawString("NO.", Ft10b, Brushes.Black, 35 + Xx, 235)
        e.Graphics.DrawString("DESCRIPTION", Ft10b, Brushes.Black, 250 + Xx, 235)

        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 565 + Xx, 225)
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, 275, 565 + Xx, 275)

        '---------------- TABLE HEADER ----------------
        Dim y As Integer = 275
        Dim UsingHight As Integer = 0
        '---------------- ITEMS ----------------
        Dim i As Integer = CurrentRow
        Dim rowHeight As Integer = 25
        Dim availableHeight As Integer = pageHeight - y

        Dim footerLineH As Integer = 30
        Dim fCount As Integer = 1 'If(Temp_x_CrPrintStyle = "Normal", VouFooterList.Count, 1)
        Dim footerExtraH As Integer = 0 '120
        Dim footerH As Integer = (fCount * footerLineH) + footerExtraH

        While i < Prt_Vr_DGV.RowCount - 1
            If UsingHight + 25 > availableHeight Then
                e.HasMorePages = True
                CurrentRow = i
                e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)
                e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)

                e.Graphics.DrawLine(Pens.Black, 30 + Xx, y, 565 + Xx, y)
                g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
                pageNo += 1
                Return
            End If
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value, Ft10, Brushes.Black, 35 + Xx, y + 2)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value.ToString & " ", Ft10, Brushes.Black, 70 + Xx, y + 2)

            If x_A5LineHide = 0 And Prt_Vr_DGV.Rows(i).Cells(6).Value.ToString = " " Then e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y + 25, 565 + Xx, y + 25)
            y += 25 'neededH
            UsingHight += 25
            i += 1
        End While
        CurrentRow = i
        '---------------- FOOTER ----------------
        Dim fH As Integer = UsingHight + (1 * 30)
        'If Temp_x_CrPrintStyle = "Normal" Then fH = UsingHight + (VouFooterList.Count * 30)
        Dim UpperFt As Integer = y + 5

        If fH > availableHeight Then
            e.HasMorePages = True
            CurrentRow = i
            g.DrawString("Page " & (pageNo), Ft9, Brushes.Black, 270 + Xx, y + 5)
            pageNo += 1
            'Line
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, y)
            e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, y)
            e.Graphics.DrawLine(Pens.Gray, 30 + Xx, y, 565 + Xx, y) 'One
            Return
        Else
            UpperFt = pageHeight - footerH - bottomSafe + 5
            e.Graphics.DrawLine(Pens.Black, 30 + Xx, 225, 30 + Xx, UpperFt)
            e.Graphics.DrawLine(Pens.Black, 65 + Xx, 225, 65 + Xx, UpperFt)
        End If
        '---------------- FOOTER (BOTTOM ALIGNED) ----------------
        Dim fy As Integer = UpperFt
        e.Graphics.DrawLine(Pens.Black, 30 + Xx, UpperFt, 565 + Xx, UpperFt) 'three
        e.Graphics.DrawLine(Pens.Black, 565 + Xx, 225, 565 + Xx, fy)

        If x_A5SignHide = 0 Then
            e.Graphics.DrawString("Authorized by__________  Received by__________" & Fr_Ft, Ft8b, Brushes.Black, 30 + Xx, UpperFt + 40)
        End If
        g.DrawString("End Page", Ft9, Brushes.Black, 35 + Xx, UpperFt + 105)
        e.HasMorePages = False
        CurrentRow = 0
        pageNo = 1
    End Sub
    Private Sub Inc3Print_Empty(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 85, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 165, 10, DWidth, DHeight)
            End Select
            yy = 110
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            'Vr_Titlte_Slip = "DESCRIPTION                        QUANITY   PRICE  AMOUNT"
            If std_DfSlip3 = False Then 'VouFont
                Yxis += 35 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 293, Yxis, Ft14b, 35)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft14b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 35
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 293, Yxis, Ft10b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft10b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 293, Yxis, Ft9, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft9, Brushes.Black, 55, Yxis)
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
        'e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        'Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & " : " & C_Address & Fr_Ft, 270, 2, Yxis, Ft8)
        End If

        'If C_Ph <> "" Then
        '    Yxis += 25
        '    e.Graphics.DrawString("Ph. No. " & " : " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        'End If
        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        Yxis += 30
        '"DESCRIPTION                           QUANITY  PRICE  AMOUNT"
        '"                                         DESCRIPTION                           "
        e.Graphics.DrawString("                                       DESCRIPTION                           ", Ft8b, Brushes.Black, 0, Yxis - 25)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)

        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5
        For i As Integer = StatusA5Pn To DCount - 1
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value.ToString & ". ", Ft8b, Brushes.Black, 2, Yxis)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value.ToString & Fr_Ft, Ft8, Brushes.Black, 15, Yxis)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        If StatusA5 = False Then
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 90, Yxis)
        End If
    End Sub
    Private Sub Inc2Print_Empty(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs)
        Dim yy As Integer = 0
        If Slipimg_vrStd = True Then
            Dim iWith As Integer = Slipimg_vr.Width '760
            Dim iHeight As Integer = Slipimg_vr.Height ' 143
            Dim DWidth As Integer = 0
            Dim DHeight As Integer = 0
            If iWith < 100 Then
                DWidth = A5img_vr.Width
            Else
                DWidth = 100
            End If
            If iHeight < 100 Then
                DHeight = A5img_vr.Height
            Else
                DHeight = 100
            End If
            Select Case x_SlipAllign
                Case "L"
                    e.Graphics.DrawImage(Slipimg_vr, 2, 10, DWidth, DHeight)
                Case "M"
                    e.Graphics.DrawImage(Slipimg_vr, 40, 10, DWidth, DHeight)
                Case "R"
                    e.Graphics.DrawImage(Slipimg_vr, 80, 10, DWidth, DHeight)
            End Select
            yy = 100
        End If
        Dim Yxis As Integer = yy
        If x_SName <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 33 * MeasureStringWidthCentMultiLine(e, x_SName & Fr_Ft, 220, Yxis, Ft13b, 33)
            Else
                e.Graphics.DrawString(x_SName & Fr_Ft, Ft13b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 33
        End If
        If x_SType <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SType & Fr_Ft, 220, Yxis, Ft9b, 30)
            Else
                e.Graphics.DrawString(x_SType & Fr_Ft, Ft9b, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        If x_SAddress <> "" Then
            If std_DfSlip3 = False Then
                Yxis += 30 * MeasureStringWidthCentMultiLine(e, x_SAddress & Fr_Ft, 220, Yxis, Ft8, 30)
            Else
                e.Graphics.DrawString(x_SAddress & Fr_Ft, Ft8, Brushes.Black, 55, Yxis)
            End If
            Yxis += 30
        End If
        'If x_SPhNo <> "" Then
        '    MeasureStringWidthCent(e, x_SPhNo & Fr_Ft, 220, Yxis, Ft8)
        '    Yxis += 30
        'End If
        If x_SeMail <> "" Then
            MeasureStringWidthCent(e, x_SeMail & Fr_Ft, 220, Yxis, Ft8)
            Yxis += 25
        End If
        'e.Graphics.DrawString(Vr_Banner_Vr & " : " & V_VrNo, Ft8, Brushes.Black, 2, Yxis)
        'Yxis += 25
        e.Graphics.DrawString(Vr_Banner_Date & " : " & V_DTime, Ft8, Brushes.Black, 2, Yxis)
        If C_Name <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Name & " : " & C_Name & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If
        If C_Address <> "" Then
            Yxis += 25
            Yxis += 25 * MeasureStringWidthMenu(e, Vr_Banner_Addr & " : " & C_Address & Fr_Ft, 210, 2, Yxis, Ft8)
        End If

        If C_Ph <> "" Then
            Yxis += 25
            e.Graphics.DrawString("Ph. No. " & C_Ph & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        If V_Chashier <> "" Then
            Yxis += 25
            e.Graphics.DrawString(Vr_Banner_Cashier & " : " & V_Chashier & Fr_Ft, Ft8, Brushes.Black, 2, Yxis)
        End If

        Yxis += 30
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 274, Yxis)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 275, Yxis)
        'If Temp_x_CrPrintStyle = "Normal" Then
        Yxis += 30
        ' "DESCRIPTION                      AMOUNT"
        ' "                    DESCRIPTION                "
        e.Graphics.DrawString("                   DESCRIPTION                ", Ft8b, Brushes.Black, 0, Yxis - 25)
        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 200, Yxis)
        'End If

        Dim DCount As Integer
        Dim No_Page As String = "End Page"
        If StatusA5 = True Then
            DCount = Prt_Vr_DGV.RowCount - 1
        Else
            No_Page = "Page " & (StatusA5Pn / 50) + 1
            DCount = StatusA5Pn + 50
        End If
        Yxis += 5

        For i As Integer = StatusA5Pn To DCount - 1
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(0).Value.ToString & ". ", Ft8b, Brushes.Black, 2, Yxis)
            e.Graphics.DrawString(Prt_Vr_DGV.Rows(i).Cells(1).Value.ToString & Fr_Ft, Ft8, Brushes.Black, 15, Yxis)
            Yxis += 25
        Next
        Yxis += 5

        e.Graphics.DrawLine(Pens.Black, 0, Yxis, 220, Yxis)
        If StatusA5 = False Then
            Yxis += 10
            e.Graphics.DrawString(No_Page, Ft8b, Brushes.Black, 40, Yxis)
        End If

    End Sub
End Module
