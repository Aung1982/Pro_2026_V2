Imports System.Data.SQLite
Imports Spire.Xls

Public Class FrmPurchaseOption
    Dim UC_Out As UC_POut2 = New UC_POut2
    Dim UCP2 As UC_P2 = New UC_P2

    Private Sub btnUsed_Click(sender As Object, e As EventArgs) Handles btnBarcodeLabel.Click
        Me.Close()

        If UC_P2.dt_Src.Rows.Count > 0 Then
            With FrmBarcodeSelect
                .DGPurchase.Rows.Clear()
                For j As Integer = 0 To UC_P2.Dgv.Rows.Count - 2
                    .DGPurchase.Rows.Add()
                    .DGPurchase.Rows(j).Cells(0).Value = True
                    .DGPurchase.Rows(j).Cells(1).Value = UC_P2.Dgv.Rows(j).Cells(1).Value
                    .DGPurchase.Rows(j).Cells(2).Value = UC_P2.Dgv.Rows(j).Cells(2).Value
                    .DGPurchase.Rows(j).Cells(3).Value = UC_P2.Dgv.Rows(j).Cells(3).Value
                    .DGPurchase.Rows(j).Cells(4).Value = UC_P2.Dgv.Rows(j).Cells(8).Value
                Next
                .ShowDialog()
            End With
        Else
            FrmBarcodePrint.ShowDialog()
        End If
    End Sub

    Private Sub btnDiscount_Click(sender As Object, e As EventArgs) Handles btnDiscount.Click
        Me.Close()
        FrmPurchaseDiscount.ShowDialog()
    End Sub

    Private Sub btnCrdSale_Click(sender As Object, e As EventArgs) Handles btnCrdSale.Click
        If chkOpening.Checked = True Then
            MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
            Exit Sub
        End If
        'If isAppInRealWorkflow = False And chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
        '    Exit Sub
        'End If
        Me.Close()
        If UC_P2.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        Dim Total_ As Double = 0
        For i As Integer = 0 To UC_P2.Dgv.Rows.Count - 1
            Total_ += UC_P2.Dgv.Rows(i).Cells(5).Value
        Next
        UC_P2.U.toCash()

    End Sub

    Private Sub btnBank_Click(sender As Object, e As EventArgs) Handles btnBank.Click
        If chkOpening.Checked = True Then
            MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Bank ဖြင့် သွင်းမရပါ။")
            Exit Sub
        End If
        'If isAppInRealWorkflow = False And chkOpening.Checked = True Then
        '    MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Bank ဖြင့် သွင်းမရပါ။")
        '    Exit Sub
        'End If
        Me.Close()
        UCP2.CashByBank(True)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If ChkPurByCury.Checked = True Then
            ChkConsig.Checked = False
            UC_P2.SelectedCurrency = Std_Currency
            UCP2.lbl_CurySign.Text = Std_Currency
        Else
            UC_P2.SelectedCurrency = ""
            UCP2.lbl_CurySign.Text = "Ks"
        End If
        Me.Close()
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnCash.Click
        Me.Close()
        Dim PayAmt As Double = ChangeNumber(UCP2.lbl_Total.Text)
        UCP2.CashSave(False, "CASH", PayAmt, 0)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles btnCashPrint.Click
        Me.Close()
        Dim PayAmt As Double = ChangeNumber(UCP2.lbl_Total.Text)
        UCP2.CashSave(True, "CASH", PayAmt, 0)
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles btnFindStock.Click
        Me.Close()
        Try
            'If Intr_Condi = True Then
            '    With FrmSerchStockItem
            '        .lblAll.Visible = True
            '        .lblF1.Visible = True
            '    End With
            'Else
            '    With FrmSerchStockItem
            '        .lblAll.Visible = False
            '        .lblF1.Visible = False
            '    End With
            'End If
            'Dim pName As String = "Cloud_Sqlite_DefineStore"
            'Dim psList() As Process
            'psList = Process.GetProcesses()
            'For Each p As Process In psList
            '    If (pName = p.ProcessName) Then
            '        With FrmSerchStockItem
            '            .lblAll.Visible = False
            '            .lblF1.Visible = False
            '        End With
            '    End If
            'Next p
        Catch ex As Exception
        End Try
        'Panel3.Visible = False
        With FrmSerchStockItem
            .StName = LoginStore
            .ShowDialog()
            UCP2.txt_Barcode.Text = .SelectBCode
        End With
        'Panel3.Hide()
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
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

    Private Sub ChkConsig_CheckedChanged(sender As Object, e As EventArgs) Handles ChkConsig.CheckedChanged
        If ChkConsig.Checked = True Then
            ChkPurByCury.Checked = False
        End If
    End Sub
    '    Select Case ChkConsig.CheckState
    '        Case CheckState.Checked
    '            If UC_P2.dt_Src.Rows.Count > 0 Then
    '                MsgBox("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ စာရင်းများရှင်းပြီးမှ ပြောင်းနိုင်ပါသည်")
    '                ChkConsig.Checked = False
    '            End If
    '            'MessageBox.Show("ChkConsig is now Checked.")
    '        Case CheckState.Unchecked
    '            'MessageBox.Show("ChkConsig is now Unchecked.")
    '            If UC_P2.dt_Src.Rows.Count > 0 Then
    '                MsgBox("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ စာရင်းများရှင်းပြီးမှ ပြောင်းနိုင်ပါသည်")
    '                ChkConsig.Checked = True
    '            End If
    '            'Case CheckState.Indeterminate
    '            '    MessageBox.Show("ChkConsig is now Indeterminate.")
    '    End Select


    Private Sub FrmPurchaseOption_Load(sender As Object, e As EventArgs) Handles Me.Load
        chkOpening.Visible = True
        btnClose.Width = 113
        chkOpening.Checked = False

        'If isAppInRealWorkflow = False Then
        '    chkOpening.Visible = True
        '    btnClose.Width = 113
        '    chkOpening.Checked = True
        'Else
        '    chkOpening.Visible = False
        '    btnClose.Width = 210
        '    chkOpening.Checked = False
        'End If

        If is_Opening Then
            chkOpening.Visible = True
            btnClose.Width = 113
            chkOpening.Checked = True
        Else
            chkOpening.Visible = False
            btnClose.Width = 210
            chkOpening.Checked = False
        End If

        If is_Consigment = True And Std_Currency <> "" Then
            ChkConsig.Visible = True
            ChkPurByCury.Visible = True
            Me.Height = 522
            btnClose.Location = New Point(1, 479)
            chkOpening.Location = New Point(120, 479 + 7)
        ElseIf is_Consigment = True And Std_Currency = "" Then
            ChkConsig.Visible = True
            ChkPurByCury.Visible = False
            Me.Height = 483
            btnClose.Location = New Point(1, 441)
            chkOpening.Location = New Point(120, 441 + 7)
        ElseIf is_Consigment = False And Std_Currency <> "" Then
            ChkConsig.Visible = False
            ChkPurByCury.Visible = True
            Me.Height = 483
            ChkPurByCury.Location = New Point(13, 408)
            btnClose.Location = New Point(1, 441)
            chkOpening.Location = New Point(120, 441 + 7)
        ElseIf is_Consigment = False And Std_Currency = "" Then
            ChkConsig.Visible = False
            ChkPurByCury.Visible = False
            Me.Height = 450
            btnClose.Location = New Point(1, 406)
            chkOpening.Location = New Point(120, 406 + 7)
        End If

        If UC_P2.dt_Src.Rows.Count > 0 Then
            ChkConsig.Enabled = False
            ChkPurByCury.Enabled = False
        Else
            ChkConsig.Enabled = True
            ChkPurByCury.Enabled = True
        End If

        'If is_Consigment = True Then
        '    ChkConsig.Visible = True
        '    Me.Height = 483
        '    btnClose.Location = New Point(1, 441)
        'Else
        '    ChkConsig.Visible = False
        '    Me.Height = 450
        '    btnClose.Location = New Point(1, 405)
        'End If
        btnClose.Focus()
    End Sub
    Private Sub btnClose_KeyDown(sender As Object, e As KeyEventArgs) Handles btnClose.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPurByCury.CheckedChanged
        'chkSaleCury.Visible = Chk_PurByCury.Checked
        If ChkPurByCury.Checked = True Then
            ChkConsig.Checked = False
            UC_P2.SelectedCurrency = Std_Currency
            UCP2.lbl_CurySign.Text = Std_Currency
        Else
            UC_P2.SelectedCurrency = ""
            UCP2.lbl_CurySign.Text = "Ks"
        End If
    End Sub

    Private Sub FrmPurchaseOption_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        If ChkPurByCury.Checked = True Then
            UCP2.lbl_CurySign.Text = Std_Currency
        Else
            UCP2.lbl_CurySign.Text = "Ks"
        End If
    End Sub
    '### Excel import
    Private Sub btnTras_Click(sender As Object, e As EventArgs) Handles btnIptExcel.Click
        Me.Close()
        If UC_Out.ChkData_Purchase() = False Then Exit Sub
        'FrmSelectBarcode.ShowDialog()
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
        Dim Qury As String = ""
        Dim PCur As Boolean = ChkPurByCury.Checked
        For i As Integer = 1 To DataGridView2.RowCount - 2
            If DataGridView2.Rows(i).Cells(0).Value.ToString <> "" Then 'And DataGridView2.Rows(i).Cells(1).Value.ToString <> "" And DataGridView2.Rows(i).Cells(2).Value.ToString <> "" Then
                With DataGridView2.Rows(i)
                    Dim ckStk As String = GetID_to_String_off("Select Barcode From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                    If ckStk = "" Then
                        MsgBox("Barcode: " & DataGridView2.Rows(i).Cells(0).Value.ToString & "  ကို register လုပ်မရပါ။")
                    Else
                        Dim pUnit As String = GetID_to_String_off("Select UName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim SUnit As String = GetID_to_String_off("Select sUName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim SCatg As String = GetID_to_String_off("Select Catg From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim CrStd As Integer = 0
                        Dim Rdr As Double = ChangeNumber(.Cells(2).Value.ToString)
                        Dim Q1U As Double = ChangeNumber(.Cells(3).Value.ToString)
                        Dim Q2U As Double = ChangeNumber(.Cells(4).Value.ToString)
                        Dim Q3U As Double = ChangeNumber(.Cells(5).Value.ToString)
                        Dim Q4U As Double = ChangeNumber(.Cells(6).Value.ToString)
                        Dim Qty As Double = 0
                        If Q1U > 0 Or Q2U > 0 Or Q3U > 0 Or Q4U > 0 Then
                            'Do Here
                            Qty = GetPUnit(SUnit, Q1U, Q2U, Q3U, Q4U)
                        Else
                            Qty = ChangeNumber(.Cells(3 + 4).Value.ToString)
                        End If
                        ' Dim Qty As Double = ChangeNumber(.Cells(3 + 4).Value.ToString)
                        Dim BPrice As Double = ChangeNumber(.Cells(4 + 4).Value.ToString)

                        Dim U1_1 As Double = ChangeNumber(.Cells(5 + 4).Value.ToString)
                        Dim U1_2 As Double = ChangeNumber(.Cells(6 + 4).Value.ToString)
                        Dim U1_3 As Double = ChangeNumber(.Cells(7 + 4).Value.ToString)

                        Dim U2_1 As Double = ChangeNumber(.Cells(8 + 4).Value.ToString)
                        Dim U2_2 As Double = ChangeNumber(.Cells(9 + 4).Value.ToString)
                        Dim U2_3 As Double = ChangeNumber(.Cells(10 + 4).Value.ToString)

                        Dim U3_1 As Double = ChangeNumber(.Cells(11 + 4).Value.ToString)
                        Dim U3_2 As Double = ChangeNumber(.Cells(12 + 4).Value.ToString)
                        Dim U3_3 As Double = ChangeNumber(.Cells(13 + 4).Value.ToString)

                        Dim U4_1 As Double = ChangeNumber(.Cells(14 + 4).Value.ToString)
                        Dim U4_2 As Double = ChangeNumber(.Cells(15 + 4).Value.ToString)
                        Dim U4_3 As Double = ChangeNumber(.Cells(16 + 4).Value.ToString)
                        'Currency 
                        Dim U1_1_f As Double = ChangeNumber(.Cells(17 + 4).Value.ToString)
                        Dim U1_2_f As Double = ChangeNumber(.Cells(18 + 4).Value.ToString)
                        Dim U1_3_f As Double = ChangeNumber(.Cells(19 + 4).Value.ToString)

                        Dim U2_1_f As Double = ChangeNumber(.Cells(20 + 4).Value.ToString)
                        Dim U2_2_f As Double = ChangeNumber(.Cells(21 + 4).Value.ToString)
                        Dim U2_3_f As Double = ChangeNumber(.Cells(22 + 4).Value.ToString)

                        Dim U3_1_f As Double = ChangeNumber(.Cells(23 + 4).Value.ToString)
                        Dim U3_2_f As Double = ChangeNumber(.Cells(24).Value.ToString)
                        Dim U3_3_f As Double = ChangeNumber(.Cells(25 + 4).Value.ToString)

                        Dim U4_1_f As Double = ChangeNumber(.Cells(26 + 4).Value.ToString)
                        Dim U4_2_f As Double = ChangeNumber(.Cells(27 + 4).Value.ToString)
                        Dim U4_3_f As Double = ChangeNumber(.Cells(28 + 4).Value.ToString)
                        'End
                        Dim s1 As Double = U1_1_f
                        Dim s2 As Double = U1_2_f
                        Dim s3 As Double = U1_3_f

                        Dim s4 As Double = U2_1_f
                        Dim s5 As Double = U2_2_f
                        Dim s6 As Double = U2_3_f

                        Dim s7 As Double = U3_1_f
                        Dim s8 As Double = U3_2_f
                        Dim s9 As Double = U3_3_f

                        Dim s10 As Double = U4_1_f
                        Dim s11 As Double = U4_2_f
                        Dim s12 As Double = U4_3_f

                        If U1_1 > 0 Then s1 = U1_1
                        If U1_2 > 0 Then s2 = U1_2
                        If U1_3 > 0 Then s3 = U1_3

                        If U2_1 > 0 Then s4 = U2_1
                        If U2_2 > 0 Then s5 = U2_2
                        If U2_3 > 0 Then s6 = U2_3

                        If U3_1 > 0 Then s7 = U3_1
                        If U3_2 > 0 Then s8 = U3_2
                        If U3_3 > 0 Then s9 = U3_3

                        If U4_1 > 0 Then s10 = U4_1
                        If U4_2 > 0 Then s11 = U4_2
                        If U4_3 > 0 Then s12 = U4_3
                        'New

                        If U1_1 = 0 And U1_2 = 0 And U1_3 = 0 And U2_1 = 0 And U2_2 = 0 And U2_2 = 0 And U3_1 = 0 And U3_2 = 0 And U3_3 = 0 And U4_1 = 0 And U4_2 = 0 And U4_3 = 0 And
                            U1_1_f = 0 And U1_2_f = 0 And U1_3_f = 0 And U2_1_f = 0 And U2_2_f = 0 And U2_3_f = 0 And U3_1_f = 0 And U3_2_f = 0 And U3_3_f = 0 And U4_1_f = 0 And U4_2_f = 0 And U4_3_f = 0 Then
                            If PCur = False Then
                                CrStd = 0
                            Else
                                CrStd = 1
                            End If
                        Else
                            If (U1_1_f > 0 Or U1_2_f > 0 Or U1_3_f > 0 Or U2_1_f > 0 Or U2_2_f > 0 Or U2_3_f > 0 Or U3_1_f > 0 Or U3_2_f > 0 Or U3_3_f > 0 Or U4_1_f > 0 Or U4_2_f > 0 Or U4_3_f > 0) And PCur = True Then
                                CrStd = 1
                                If PCur = False Then
                                    MsgBox("အဝယ်စာရင်းအား Currency နှင့် သတ်မှတ်ထားပါမှ အရောင်းကို Currency တန်ဘိုးနှင့်သတ်မှတ်နိုင်သည်။ Line No. " & i + 1)
                                    Exit Sub
                                End If
                            Else
                                CrStd = 0
                            End If
                        End If

                        Dim BDisPer As Double = 0
                        Dim BDis As Double = 0
                        Dim SName As String = .Cells(1).Value.ToString
                        SName = SName.Replace(vbCrLf, " ")
                        SName = SName.Replace("'", "")
                        SName = SName.Replace("""", "")

                        'Dim SCatg As String = .Cells(2).Value.ToString
                        'SCatg = SCatg.Replace(vbCrLf, " ")
                        'SCatg = SCatg.Replace("'", "")
                        'SCatg = SCatg.Replace("""", "")

                        Dim bCode As String = .Cells(0).Value.ToString
                        bCode = bCode.Replace(vbCrLf, " ")
                        bCode = bCode.Replace("'", "")
                        bCode = bCode.Replace("""", "")
                        'Check 
                        Dim ds As New DataSet
                        ds = New DataSet()
                        Dim da As SQLiteDataAdapter
                        Dim strQuery As String = " UPPER(Barcode) = UPPER('" & bCode & "') and UPPER(Store) = UPPER('" & LoginStore & "')"
                        da = New SQLiteDataAdapter("Select CrStd From TblStock Where " & strQuery & " LIMIT 1", con_off)
                        da.Fill(ds, "A")
                        If ds.Tables("A").Rows().Count > 0 Then
                            With ds.Tables("A").Rows(0)
                                If .Item("CrStd") <> CrStd Then
                                    MsgBox("Barcode: " & bCode & " ရောင်းဈေးသတ်မှတ်ထားသည့် Currency မတူသဖြင့် စာရင်းသွင်းမရပါ။ Line No. " & i + 1)
                                    Exit Sub
                                End If
                            End With
                        End If
                        'end
                        Dim St_Dt As String = ""
                        If is_ExpiredUsed = True Then
                            Try
                                Dim eDay As Integer = ChangeNumber(.Cells(29 + 4).Value.ToString)
                                Dim eMonth As Integer = ChangeNumber(.Cells(30 + 4).Value.ToString)
                                Dim eYear As Integer = ChangeNumber(.Cells(31 + 4).Value.ToString)
                                If DateCheck(eDay, eMonth, eYear) = True Then
                                    St_Dt = New Date(eYear, eMonth, eDay)
                                End If
                            Catch ex As Exception
                                St_Dt = ""
                            End Try
                        End If
                        Dim _SubCatg As String = GetID_to_String_off("Select SubCatg From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")
                        Dim _BrdName As String = GetID_to_String_off("Select BrdnName From TblStock Where UPPER(Barcode) = UPPER('" & DataGridView2.Rows(i).Cells(0).Value.ToString & "') and UPPER(Store) = UPPER('" & LoginStore & "') LIMIT 1")

                        Dim PrvImei As String = ""
                        'If is_ImeiUsed = True Then
                        '    PrvImei = PurchasedIMEI
                        'End If
                        UC_P2.dt_Src.Rows.Add(New Object() {UC_P2.dt_Src.Rows.Count + 1, bCode, SName,
                    SCatg, Rdr, pUnit, BPrice, 0, 0, s1, s2, s3, s4, s5, s6,
                    s7, s8, s9, s10, s11, s12, Qty, "", LoginStore,
                    CrStd, (BPrice - BDis) * Qty, SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, 0, 0})

                        '      dt_Src.Rows.Add(New Object() {dt_Src.Rows.Count + 1, txtBCode.Text.Trim, cboItemName.Text,
                        '_Catg, 0, _PUnit, BPrice, 0, 0, SPrice1, SPrice2, SPrice3, Spk1, Spk2, Spk3,
                        'u3Spk1, u3Spk2, u3Spk3, u4Spk1, u4Spk2, u4Spk3, Qty, "", LoginStore,
                        'CrySaleItem, (BPrice - BDis) * Qty, _SUnit, St_Dt, _SubCatg, _BrdName, PrvImei, isImei_, isFoc_})
                    End If
                End With
                'Else
                '    MsgBox("Wrong Format at Row No. " & i)
                '    Exit Sub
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
        Me.Close()
    End Sub
End Class