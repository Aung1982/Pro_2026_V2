Public Class FrmCashOut
    Public ReadOnly _cashOutControls As New Dictionary(Of String, UserControl)
    Private ReadOnly _ucRepaidAdvanceReceived As New UC_RepaidAdvanceReceived
    Private ReadOnly _ucAdvancePayment As New UC_AdvancePayment
    Private ReadOnly _ucOtherReceivable As New UC_OtherReceivable
    Private ReadOnly _ucRepaidLoan As New UC_RepaidLoan
    Private ReadOnly _ucPaidToSupplier As New UC_PaidToSupplier
    Private ReadOnly _ucPaidtoConsignment As New UC_PaidtoConsignment
    Private ReadOnly _ucInternalTransferPaid As New UC_InternalTransferPaid
    Private ReadOnly _ucCashDrawing As New UC_CashDrawing
    Private ReadOnly _ucPrepaidExpenses As New UC_PrepaidExpenses
    Public _activeCashOutCode As String = ""
    Private Sub ShowCashInControl(key As String, createControl As Func(Of UserControl))
        Dim ctrl As UserControl = Nothing
        If Not _cashOutControls.TryGetValue(key, ctrl) Then
            ctrl = createControl()
            ctrl.Dock = DockStyle.Fill
            _cashOutControls.Add(key, ctrl)
        End If

        pnlRightContent.SuspendLayout()
        pnlRightContent.Controls.Clear()
        pnlRightContent.Controls.Add(ctrl)
        ctrl.BringToFront()
        pnlRightContent.ResumeLayout()
    End Sub
    Private Sub SetSelectedMenuButton(selectedButton As Button)
        For Each ctrl As Control In pnlLeftMenu.Controls
            If TypeOf ctrl Is Button Then
                Dim btn As Button = DirectCast(ctrl, Button)
                btn.BackColor = Color.White
                btn.ForeColor = Color.Black
            End If
        Next
        selectedButton.BackColor = Color.FromArgb(54, 124, 196)
        selectedButton.ForeColor = Color.White
    End Sub
    Private Sub SetSelectedMenuPanel(selectedPanel As Panel, selectedLabel As Label, selectedTxt As TextBox)
        For Each ctrl As Control In pnlLeftMenu.Controls
            If TypeOf ctrl Is Panel Then
                Dim btn As Panel = DirectCast(ctrl, Panel)
                btn.BackColor = Color.White
                '==== New
                For Each Subctrl As Control In btn.Controls
                    If TypeOf Subctrl Is Label Then
                        Dim SubLbl As Label = DirectCast(Subctrl, Label)
                        SubLbl.ForeColor = Color.Black
                    End If
                    'New
                    If TypeOf Subctrl Is TextBox Then
                        Dim Subtxt As TextBox = DirectCast(Subctrl, TextBox)
                        Subtxt.ForeColor = Color.FromArgb(188, 188, 188)
                        Subtxt.BackColor = Color.White
                    End If
                Next
                '==== End New
            End If
        Next
        selectedPanel.BackColor = Color.FromArgb(26, 92, 107)
        selectedLabel.ForeColor = Color.White
        selectedTxt.ForeColor = Color.FromArgb(125, 125, 125) ' Color.White
        selectedTxt.BackColor = Color.FromArgb(26, 92, 107)
    End Sub

    Private Sub pnlRepaidAdvanceReceived_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlRepaidAdvanceReceived.MouseClick, lblRepaidAdvanceReceived.MouseClick, txtRepaidAdvanceReceived.MouseClick
        ShowCashInControl("Repaid_Advance_Received", Function() _ucRepaidAdvanceReceived)
        _ucRepaidAdvanceReceived.LoadIni()
        SetSelectedMenuPanel(pnlRepaidAdvanceReceived, lblRepaidAdvanceReceived, txtRepaidAdvanceReceived)
    End Sub

    Private Sub pnlAdvancePayment_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlAdvancePayment.MouseClick, lblAdvancePayment.MouseClick, txtAdvancePayment.MouseClick
        ShowCashInControl("Repaid_Advance_Received", Function() _ucAdvancePayment)
        _ucAdvancePayment.LoadIni()
        SetSelectedMenuPanel(pnlAdvancePayment, lblAdvancePayment, txtAdvancePayment)
    End Sub

    Private Sub pnlOtherReceivable_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlOtherReceivable.MouseClick, lblOtherReceivable.MouseClick, txtOtherReceivable.MouseClick
        ShowCashInControl("Other_Receivable", Function() _ucOtherReceivable)
        _ucOtherReceivable.LoadIni()
        SetSelectedMenuPanel(pnlOtherReceivable, lblOtherReceivable, txtOtherReceivable)
    End Sub
    'pnlRepaidLoan
    Private Sub pnlRepaidLoan_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlRepaidLoan.MouseClick, lblRepaidLoan.MouseClick, txtRepaidLoan.MouseClick
        ShowCashInControl("Repaid_Loan", Function() _ucRepaidLoan)
        _activeCashOutCode = "SOutBankAmt"
        _ucRepaidLoan.LoadIni()
        SetSelectedMenuPanel(pnlRepaidLoan, lblRepaidLoan, txtRepaidLoan)
    End Sub

    Private Sub pnlPaidtoSupplier_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlPaidtoSupplier.MouseClick, lblPaidtoSupplier.MouseClick, txtPaidtoSupplier.MouseClick
        ShowCashInControl("Repaid_Loan", Function() _ucPaidToSupplier)
        _activeCashOutCode = "SOutByAmt"
        _ucPaidToSupplier.LoadIni()
        SetSelectedMenuPanel(pnlPaidtoSupplier, lblPaidtoSupplier, txtPaidtoSupplier)
    End Sub

    Private Sub pnlPaidtoConsignment_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlPaidtoConsignment.MouseClick, lblPaidtoConsignment.MouseClick ', txtPaidtoConsignment.MouseClick
        ShowCashInControl("Paid_to_Consignment", Function() _ucPaidtoConsignment)
        _activeCashOutCode = "SOutConsg"
        _ucPaidtoConsignment.LoadIni()
        SetSelectedMenuPanel(pnlPaidtoConsignment, lblPaidtoConsignment, txtPaidtoConsignment)
    End Sub

    Private Sub pnlInternalTransferPaid_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlInternalTransferPaid.MouseClick, lblInternalTransferPaid.MouseClick, txtInternalTransferPaid.MouseClick
        ShowCashInControl("Internal_Transfer_Paid", Function() _ucInternalTransferPaid)
        _activeCashOutCode = "TrOut"
        _ucInternalTransferPaid.LoadIni()
        SetSelectedMenuPanel(pnlInternalTransferPaid, lblInternalTransferPaid, txtInternalTransferPaid)
    End Sub

    Private Sub pnlCashDrawing_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlCashDrawing.MouseClick, lblCashDrawing.MouseClick, txtCashDrawing.MouseClick
        ShowCashInControl("Cash_Drawing", Function() _ucCashDrawing)
        _activeCashOutCode = "PD§"
        _ucCashDrawing.LoadIni()
        SetSelectedMenuPanel(pnlCashDrawing, lblCashDrawing, txtCashDrawing)
    End Sub
    'pnlPrepaidExpenses
    Private Sub pnlPrepaidExpenses_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlPrepaidExpenses.MouseClick, lblPrepaidExpenses.MouseClick, txtPrepaidExpenses.MouseClick
        ShowCashInControl("Prepaid_Expenses", Function() _ucPrepaidExpenses)
        _activeCashOutCode = "PrePaidExpense"
        _ucPrepaidExpenses.LoadIni()
        SetSelectedMenuPanel(pnlPrepaidExpenses, lblPrepaidExpenses, txtPrepaidExpenses)
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If String.IsNullOrWhiteSpace(_activeCashOutCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Select Case _activeCashOutCode
            Case "COutSaYanBack"
                _ucRepaidAdvanceReceived.DoAction_Customer()

            Case "SOutSaYanPay"
                _ucAdvancePayment.DoAction_Customer()

            Case "SOutBankAmt"
                _ucRepaidLoan.DoAction()

            Case "TrOut"
                _ucInternalTransferPaid.DoAction()

            Case "SOutConsg"
                _ucPaidtoConsignment.DoAction()

            Case "SOutByAmt"
                '_ucPaidToSupplier.DoAction();

            Case "PD§"
                _ucCashDrawing.DoAction()

            Case "PrePaidExpense"
                _ucPrepaidExpenses.DoAction()
        End Select

    End Sub

    Private Sub FrmCashOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        'If is_Consigment = False Then
        '    pnlPaidtoConsignment.Enabled = False
        '    lblPaidtoConsignment.Enabled = False
        ''    txtPaidtoConsignment.Enabled = False
        'Else
        pnlPaidtoConsignment.Enabled = True
            lblPaidtoConsignment.Enabled = True
        'txtPaidtoConsignment.Enabled = True
        'End If

    End Sub


End Class