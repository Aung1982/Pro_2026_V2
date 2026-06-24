Imports System.Data.SQLite
Imports Spire.Xls

Public Class FrmPurchaseOption
    Dim UC_Out As UC_POut2 = New UC_POut2
    Dim UCP2 As UC_P2 = New UC_P2

    'Private Sub btnUsed_Click(sender As Object, e As EventArgs)
    '    Me.Close()

    '    If UC_P2.dt_Src.Rows.Count > 0 Then
    '        With FrmBarcodeSelect
    '            .DGPurchase.Rows.Clear()
    '            For j As Integer = 0 To UC_P2.Dgv.Rows.Count - 2
    '                .DGPurchase.Rows.Add()
    '                .DGPurchase.Rows(j).Cells(0).Value = True
    '                .DGPurchase.Rows(j).Cells(1).Value = UC_P2.Dgv.Rows(j).Cells(1).Value
    '                .DGPurchase.Rows(j).Cells(2).Value = UC_P2.Dgv.Rows(j).Cells(2).Value
    '                .DGPurchase.Rows(j).Cells(3).Value = UC_P2.Dgv.Rows(j).Cells(3).Value
    '                .DGPurchase.Rows(j).Cells(4).Value = UC_P2.Dgv.Rows(j).Cells(8).Value
    '            Next
    '            .ShowDialog()
    '        End With
    '    Else
    '        FrmBarcodePrint.ShowDialog()
    '    End If
    'End Sub



    'Private Sub btnDraft_Click(sender As Object, e As EventArgs)
    '    Me.Close()
    '    Dim CName As String = ""
    '    If UCP2.lbl_CustomerName.Text = "" Then
    '        Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '        If d2 = 6 Then
    '            With FrmPurchaseDraftPName
    '                .ShowDialog()
    '                CName = .txtSearch.Text
    '            End With
    '        End If
    '    Else
    '        CName = UCP2.lbl_CustomerName.Text
    '    End If

    '    UCP2.SaveDraft(CName)
    'End Sub

    'Private Sub ChkConsig_CheckedChanged(sender As Object, e As EventArgs)
    '    If ChkConsig.Checked = True Then
    '        ChkPurByCury.Checked = False
    '    End If
    'End Sub

    Private Sub FrmPurchaseOption_Load(sender As Object, e As EventArgs) Handles Me.Load

        Button8.Visible = is_Opening

        '    chkOpening.Visible = True
        ''btnClose.Width = 113
        'chkOpening.Checked = False

        'If is_Opening Then
        '    chkOpening.Visible = True
        '    'btnClose.Width = 113
        '    chkOpening.Checked = True
        'Else
        '    chkOpening.Visible = False
        '    'btnClose.Width = 210
        '    chkOpening.Checked = False
        'End If

        'If is_Consigment = True And Std_Currency <> "" Then
        '    ChkConsig.Visible = True
        '    ChkPurByCury.Visible = True
        '    'Me.Height = 522
        '    'btnClose.Location = New Point(1, 479)
        '    'chkOpening.Location = New Point(120, 479 + 7)
        'ElseIf is_Consigment = True And Std_Currency = "" Then
        '    ChkConsig.Visible = True
        '    ChkPurByCury.Visible = False
        '    'Me.Height = 483
        '    'btnClose.Location = New Point(1, 441)
        '    'chkOpening.Location = New Point(120, 441 + 7)
        'ElseIf is_Consigment = False And Std_Currency <> "" Then
        '    ChkConsig.Visible = False
        '    ChkPurByCury.Visible = True
        '    'Me.Height = 483
        '    'ChkPurByCury.Location = New Point(13, 408)
        '    'btnClose.Location = New Point(1, 441)
        '    'chkOpening.Location = New Point(120, 441 + 7)
        'ElseIf is_Consigment = False And Std_Currency = "" Then
        '    ChkConsig.Visible = False
        '    ChkPurByCury.Visible = False
        '    'Me.Height = 450
        '    'btnClose.Location = New Point(1, 406)
        '    'chkOpening.Location = New Point(120, 406 + 7)
        'End If

        'If UC_P2.dt_Src.Rows.Count > 0 Then
        '    ChkConsig.Enabled = False
        '    ChkPurByCury.Enabled = False
        'Else
        '    ChkConsig.Enabled = True
        '    ChkPurByCury.Enabled = True
        'End If

        DataGridView7.Focus()
    End Sub

    'Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs)

    '    If ChkPurByCury.Checked = True Then
    '        ChkConsig.Checked = False
    '        UC_P2.SelectedCurrency = Std_Currency
    '        UCP2.lbl_CurySign.Text = Std_Currency
    '    Else
    '        UC_P2.SelectedCurrency = ""
    '        UCP2.lbl_CurySign.Text = "Ks"
    '    End If
    'End Sub

    Private Sub FrmPurchaseOption_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        'If ChkPurByCury.Checked = True Then
        '    UCP2.lbl_CurySign.Text = Std_Currency
        'Else
        '    UCP2.lbl_CurySign.Text = "Ks"
        'End If
    End Sub
    '### Excel import

    Private Function GetPUnit(ByVal sUnit As String, ByVal u1 As Double, ByVal u2 As Double, ByVal u3 As Double, ByVal u4 As Double) As Double
        Dim Rtn As Double = 0
        Try
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sQy As String = "Select D.u1Name,D.u2Name,D.u3Name,D.u4Name,D.u1Qty,D.u2Qty,D.u3Qty,D.u4Qty From TblSaleUnit As D Where sUName = '" & sUnit & "'"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sQy, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                With ds.Tables("A").Rows(0)
                    Dim Ou1 As Double = ChangeNumber(.Item("u1Qty").ToString)
                    Dim Ou2 As Double = ChangeNumber(.Item("u2Qty").ToString)
                    Dim Ou3 As Double = ChangeNumber(.Item("u3Qty").ToString)
                    Dim Ou4 As Double = ChangeNumber(.Item("u4Qty").ToString)

                    Dim u1TotalQ As Double = 0
                    'အားလုံးကို unit 1 Qty ပြောင်းပြီး (အဝယ် ၁ မှာရှိတဲ့ unit 1 ပမာဏနှင့်မြောက်)
                    If Ou1 > 0 And u1 > 0 Then u1TotalQ += u1
                    If Ou2 > 0 And u2 > 0 Then u1TotalQ += (u2 / Ou2)
                    If Ou3 > 0 And u3 > 0 Then u1TotalQ += (u3 / (Ou2 * Ou3))
                    If Ou4 > 0 And u4 > 0 Then u1TotalQ += (u4 / (Ou2 * Ou3 * Ou4))
                    Rtn = u1TotalQ / Ou1

                End With
            End If

        Catch ex As Exception

        End Try
        Return Rtn
    End Function
    Private Sub AddDGV()
        'Dim Qury As String = ""
        'Dim PCur As Boolean = UC_POut2.Chk_PurByCury.Checked
        Me.Cursor = Cursors.WaitCursor
        Try
            For i As Integer = 1 To DataGridView2.RowCount - 2
                If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" Then
                    With DataGridView2.Rows(i)
                        Dim bCode As String = .Cells(0).Value.ToString
                        bCode = bCode.Replace(vbCrLf, " ")
                        bCode = bCode.Replace("'", "")
                        bCode = bCode.Replace("""", "")

                        Dim ckStk As String = ""
                        Dim SCatg As String = ""
                        Dim pUnit As String = ""
                        Dim SUnit As String = ""
                        Dim CrySaleItem As Integer = 0
                        Dim _SubCatg As String = ""
                        Dim _BrdName As String = ""
                        Dim SName As String = ""
                        Dim ds As New DataSet
                        Dim da As SQLiteDataAdapter
                        da = New SQLiteDataAdapter("Select Barcode,UName,sUName,Catg,IFNULL(CrStd,0) As CrStd,SubCatg,BrdnName,StockName From TblStock Where UPPER(Barcode) = UPPER('" &
                                                                  bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1", con_off)
                        da.Fill(ds, "E")
                        If ds.Tables("E").Rows.Count > 0 Then
                            ckStk = ds.Tables("E").Rows(0).Item("Barcode").ToString
                            SCatg = ds.Tables("E").Rows(0).Item("Catg").ToString
                            pUnit = ds.Tables("E").Rows(0).Item("UName").ToString
                            SUnit = ds.Tables("E").Rows(0).Item("sUName").ToString
                            CrySaleItem = ds.Tables("E").Rows(0).Item("CrStd")
                            _SubCatg = ds.Tables("E").Rows(0).Item("SubCatg").ToString
                            _BrdName = ds.Tables("E").Rows(0).Item("BrdnName").ToString
                            SName = ds.Tables("E").Rows(0).Item("StockName").ToString
                        End If
                        If ckStk = "" Then
                            MsgBox("Barcode: " & DataGridView2.Rows(i).Cells(0).Value.ToString & "  ကို register လုပ်မရပါ။")
                        Else

                            'Dim CrStd As Integer = 0
                            'Dim Rdr As Double = ChangeNumber(.Cells(2).Value.ToString)
                            'Dim Q1U As Double = ChangeNumber(.Cells(3).Value.ToString)
                            'Dim Q2U As Double = ChangeNumber(.Cells(4).Value.ToString)
                            'Dim Q3U As Double = ChangeNumber(.Cells(5).Value.ToString)
                            'Dim Q4U As Double = ChangeNumber(.Cells(6).Value.ToString)
                            Dim Qty As Double = ChangeNumber(.Cells(2).Value.ToString)
                            'If Q1U > 0 Or Q2U > 0 Or Q3U > 0 Or Q4U > 0 Then
                            '    Qty = GetPUnit(SUnit, Q1U, Q2U, Q3U, Q4U)
                            'Else
                            '    Qty = ChangeNumber(.Cells(3 + 4).Value.ToString)
                            'End If

                            Dim BPrice As Double = ChangeNumber(.Cells(3).Value.ToString)
                            Dim BDisPer As Double = 0
                            Dim BDis As Double = ChangeNumber(.Cells(4).Value.ToString)

                            'end
                            Dim St_Dt As String = ""
                            If is_ExpiredUsed Then
                                If .Cells(5).Value.ToString <> "" And .Cells(6).Value.ToString <> "" And .Cells(7).Value.ToString <> "" Then
                                    Try
                                        Dim eDay As Integer = ChangeNumber(.Cells(5).Value.ToString)
                                        Dim eMonth As Integer = ChangeNumber(.Cells(6).Value.ToString)
                                        Dim eYear As Integer = ChangeNumber(.Cells(7).Value.ToString)
                                        If DateCheck(eDay, eMonth, eYear) = True Then
                                            St_Dt = New Date(eYear, eMonth, eDay)
                                        End If
                                    Catch ex As Exception
                                        St_Dt = ""
                                    End Try
                                End If
                            End If

                            Dim PrvImei As String = ""
                            UC_P2.dt_Src.Rows.Add(New Object() {UC_P2.dt_Src.Rows.Count + 1, bCode, SName, SCatg, 0, pUnit, BPrice, 0, BDis, 0, 0, 0, 0, 0, 0,
                        0, 0, 0, 0, 0, 0, Qty, "", LoginStore, CrySaleItem, (BPrice - BDis) * Qty, SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, 0, 0})
                        End If
                    End With
                End If

            Next
            For j As Integer = 0 To DataGridView2.RowCount - 2
                DataGridView2.Rows.RemoveAt(0)
            Next
            DataGridView2.DataSource = Nothing
            If UC_P2.dt_Src.Rows.Count > 0 Then
                UC_P2.U.AddingToDgv()
                UC_P2.U.Cal_Total()
            End If
            Me.Cursor = Cursors.Arrow
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            MsgBox(ex.Message)
        End Try
        DataGridView2.Cursor = Cursors.Arrow
        Me.Close()
    End Sub

    Private Sub btnHome_Click_1(sender As Object, e As EventArgs) Handles btnHome.Click
        Me.Close()
        Dim PayAmt As Double = ChangeNumber(UCP2.lbl_Total.Text)
        UCP2.CashSave(False, "CASH", PayAmt, 0, False)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        Dim PayAmt As Double = ChangeNumber(UCP2.lbl_Total.Text)
        UCP2.CashSave(True, "CASH", PayAmt, 0, False)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'If chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
        '    Exit Sub
        'End If
        Me.Close()
        If UC_P2.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        'Dim Total_ As Double = 0
        'Dim Dis_ As Double = 0
        'Dim Qty_ As Double = 0
        'Dim Foc_ As Double = 0
        'For j As Integer = 0 To UC_P2.dt_Src.Rows.Count - 1
        '    With UC_P2.dt_Src.Rows(j)
        '        If .Item("isFOC") = 1 Then
        '            Foc_ += .Item("Qty") * .Item("BPrice")
        '        Else
        '            Total_ += .Item("Qty") * .Item("BPrice")
        '            Dis_ += .Item("Qty") * .Item("BDis")
        '        End If
        '        Qty_ += .Item("Qty")
        '    End With
        'Next
        'lbl_Total.Text = Tp(Total_ - Dis_)
        'Dim Total_ As Double = 0
        'For i As Integer = 0 To UC_P2.Dgv.Rows.Count - 1
        '    Total_ += UC_P2.Dgv.Rows(i).Cells(5).Value
        'Next
        UC_P2.U.toCash()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'If chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Bank ဖြင့် သွင်းမရပါ။")
        '    Exit Sub
        'End If

        Me.Close()
        UCP2.CashByBank(True)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
        With frmFindStockNew
            .StName = LoginStore
            .ShowDialog()
            UCP2.txt_Barcode.Text = .SelectBCode
        End With
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Me.Close()
        If UC_Out.ChkData_Purchase() = False Then Exit Sub
        Dim OpenFileDialog1 As New OpenFileDialog
        If OpenFileDialog1.ShowDialog = Windows.Forms.DialogResult.OK Then
            Dim FileName As String = OpenFileDialog1.FileName.ToUpper
            Dim workbook As Workbook = New Workbook
            workbook.LoadFromFile(FileName)
            Dim sheet As Worksheet = workbook.Worksheets(0)
            Dim dt As DataTable = sheet.ExportDataTable
            DataGridView2.DataSource = sheet.ExportDataTable
            AddDGV()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
        Dim CName As String = ""
        If UCP2.lbl_CustomerName.Text = "" Then
            Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                With FrmPurchaseDraftPName
                    .ShowDialog()
                    CName = .txtSearch.Text
                End With
            End If
        Else
            CName = UCP2.lbl_CustomerName.Text
        End If

        UCP2.SaveDraft(CName)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()

        If UC_P2.dt_Src.Rows.Count > 0 Then
            With FrmBarcodeSelect
                '.DGPurchase.Rows.Clear()
                'For j As Integer = 0 To UC_P2.Dgv.Rows.Count - 2
                '    .DGPurchase.Rows.Add()
                '    .DGPurchase.Rows(j).Cells(0).Value = True
                '    .DGPurchase.Rows(j).Cells(1).Value = UC_P2.Dgv.Rows(j).Cells(1).Value
                '    .DGPurchase.Rows(j).Cells(2).Value = UC_P2.Dgv.Rows(j).Cells(2).Value
                '    .DGPurchase.Rows(j).Cells(3).Value = UC_P2.Dgv.Rows(j).Cells(3).Value
                '    .DGPurchase.Rows(j).Cells(4).Value = UC_P2.Dgv.Rows(j).Cells(8).Value
                'Next
                .ShowDialog()
            End With
        Else
            FrmBarcodePrint.ShowDialog()
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        If UC_POut2.Chk_Consig.Checked = True Then
            MsgBox("Consign ဖြင့်စာရင်းသွင်းရန်ပြုလုပ်ထားသဖြင့် စာရင်းဖွင့်စာရင်းသွင်းမရပါ။")
            Exit Sub
        End If
        If UC_P2.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'UC_POut2.Chk_PurByCury.Enabled = True

        Me.Close()

        Dim PayAmt As Double = ChangeNumber(UCP2.lbl_Total.Text)
        UCP2.CashSave(False, "CASH", PayAmt, 0, True)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        FrmRegisterBCode.ShowDialog()
    End Sub
End Class