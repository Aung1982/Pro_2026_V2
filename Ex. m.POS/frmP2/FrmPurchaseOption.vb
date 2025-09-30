Imports System.Drawing.Printing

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

    Private Sub btnTras_Click(sender As Object, e As EventArgs) Handles btnIptExcel.Click
        Me.Close()
        If UC_Out.ChkData_Purchase() = False Then Exit Sub
        FrmSelectBarcode.ShowDialog()
    End Sub


    Private Sub btnDiscount_Click(sender As Object, e As EventArgs) Handles btnDiscount.Click
        Me.Close()
        FrmPurchaseDiscount.ShowDialog()
    End Sub

    Private Sub btnCrdSale_Click(sender As Object, e As EventArgs) Handles btnCrdSale.Click
        If isAppInRealWorkflow = False And chkOpening.Checked = True Then
            MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Suppliter ထည့်မရပါ။")
            Exit Sub
        End If
        Me.Close()
        If UC_P2.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If

        Dim Total_ As Double = 0
        'Dim Discount_ As Double = 0
        For i As Integer = 0 To UC_P2.Dgv.Rows.Count - 1
            Total_ += UC_P2.Dgv.Rows(i).Cells(5).Value
            'Discount_ += UC_P2.Dgv.Rows(i).Cells(6).Value
        Next

        With FrmPurchaseSupplier
            .txtRemKs.Text = "0"
            .txtRemC.Text = "0"
            .txtRemain.Text = "0"
            .txtTotalRemain.Text = "0"

            .txtTotal.Text = Total_
            .txtCurStd.Text = UC_P2.SelectedCurrency
            .txtCash.Text = "0"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnBank_Click(sender As Object, e As EventArgs) Handles btnBank.Click
        If isAppInRealWorkflow = False And chkOpening.Checked = True Then
            MsgBox("စာရင်းဖွင့်သွင်းရာတွင် Bank ဖြင့် သွင်းမရပါ။")
            Exit Sub
        End If
        Me.Close()
        UCP2.CashByBank(True)
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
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
            If Intr_Condi = True Then
                With FrmSerchStockItem
                    .lblAll.Visible = True
                    .lblF1.Visible = True
                End With
            Else
                With FrmSerchStockItem
                    .lblAll.Visible = False
                    .lblF1.Visible = False
                End With
            End If
            Dim pName As String = "Cloud_Sqlite_DefineStore"
            Dim psList() As Process
            psList = Process.GetProcesses()
            For Each p As Process In psList
                If (pName = p.ProcessName) Then
                    With FrmSerchStockItem
                        .lblAll.Visible = False
                        .lblF1.Visible = False
                    End With
                End If
            Next p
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
        If isAppInRealWorkflow = False Then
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
End Class