Imports System.Runtime.CompilerServices

Public Class FrmCashIn
    Public ReadOnly _cashInControls As New Dictionary(Of String, UserControl)
    Public _activeCashInCode As String = ""
    Private ReadOnly _ucReceivedOther As New UCReceivedOtherReceiable
    Private ReadOnly _ucOtherIncome As New UC_OtherIncome
    Private ReadOnly _ucCapital As New UC_CapitalIn
    Private ReadOnly _ucBankLone As New UC_BankLoneIn
    Private ReadOnly _ucReceivedAdvancePayment As New UC_ReceivedAdvancePayment
    Private ReadOnly _ucSaYanBack As New UC_SaYanBack
    Private ReadOnly _ucPre_received_Income As New UC_Pre_received_Income
    Private ReadOnly _ucYaShi_PayYanShi_Expense As New UC_YaShi_PayYanShi_Expense
    Private ReadOnly _ucOtherPayable As New UC_OtherPayable
    Private ReadOnly _ucAccruedIncome As New UC_AccruedIncome
    Private ReadOnly _ucAccountReceivable As New UC_AccountReceivable

    Private Sub ShowCashInControl(key As String, createControl As Func(Of UserControl))
        Dim ctrl As UserControl = Nothing
        If Not _cashInControls.TryGetValue(key, ctrl) Then
            ctrl = createControl()
            ctrl.Dock = DockStyle.Fill
            _cashInControls.Add(key, ctrl)
        End If

        pnlRightContent.SuspendLayout()
        pnlRightContent.Controls.Clear()
        pnlRightContent.Controls.Add(ctrl)
        ctrl.BringToFront()
        pnlRightContent.ResumeLayout()
        '_activeCashInCode = key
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

    Private Sub pnlGetCredit_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlGetCredit.MouseClick, lblGetCredit.MouseClick, txtGetCredit.MouseClick
        ShowCashInControl("ACCOUNT_RECEIVABLE", Function() _ucAccountReceivable)
        _ucAccountReceivable.LoadIni()
        SetSelectedMenuPanel(pnlGetCredit, lblGetCredit, txtGetCredit)
    End Sub

    Private Sub pnlSaYanBack_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlSaYanBack.MouseClick, lblSaYanBack.MouseClick, txtSaYanBack.MouseClick
        ShowCashInControl(" Receivable_Advance_Payment", Function() _ucSaYanBack)
        _ucSaYanBack.LoadIni()
        SetSelectedMenuPanel(pnlSaYanBack, lblSaYanBack, txtSaYanBack)
    End Sub

    Private Sub pnlRecevedOtherReceiable_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlRecevedOtherReceiable.MouseClick, lblRecevedOtherReceiable.MouseClick, txtRecevedOtherReceiable.MouseClick
        ShowCashInControl("RECEIVED_OTHER_RECEIVABLE", Function() _ucReceivedOther)
        _ucReceivedOther.LoadIni()
        SetSelectedMenuPanel(pnlRecevedOtherReceiable, lblRecevedOtherReceiable, txtRecevedOtherReceiable)
    End Sub

    Private Sub pnlOtherIncome_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlOtherIncome.MouseClick, lblOtherIncome.MouseClick, txtOtherIncome.MouseClick
        ShowCashInControl("OTHER_INCOME", Function() _ucOtherIncome)
        _activeCashInCode = "GenIncome"
        _ucOtherIncome.LoadIni()
        SetSelectedMenuPanel(pnlOtherIncome, lblOtherIncome, txtOtherIncome)
    End Sub
    Private Sub pnlCapital_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlCapital.MouseClick, lblCapital.MouseClick, txtCapital.MouseClick
        ShowCashInControl("CAPITAL", Function() _ucCapital)
        _activeCashInCode = "CapitalIn"
        _ucCapital.LoadIni()
        SetSelectedMenuPanel(pnlCapital, lblCapital, txtCapital)
    End Sub

    Private Sub pnlBankLone_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlBankLone.MouseClick, lblBankLone.MouseClick, txtBankLone.MouseClick
        ShowCashInControl("BANK_LONE", Function() _ucBankLone)
        _activeCashInCode = "OthInBnk"
        _ucBankLone.LoadIni()
        SetSelectedMenuPanel(pnlBankLone, lblBankLone, txtBankLone)
    End Sub

    Private Sub pnlSaYanYa_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlSaYanYa.MouseClick, lblSaYanYa.MouseClick, txtSaYanYa.MouseClick
        ShowCashInControl("Received_Advance_Payment", Function() _ucReceivedAdvancePayment)
        _ucReceivedAdvancePayment.LoadIni()
        SetSelectedMenuPanel(pnlSaYanYa, lblSaYanYa, txtSaYanYa)
    End Sub

    Private Sub pnlPre_received_Income_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlPre_received_Income.MouseClick, lblPre_received_Income.MouseClick, txtPre_received_Income.MouseClick
        ShowCashInControl("Pre-received_Income", Function() _ucPre_received_Income)
        _activeCashInCode = "PrePaidIncome"
        _ucPre_received_Income.LoadIni()
        SetSelectedMenuPanel(pnlPre_received_Income, lblPre_received_Income, txtPre_received_Income)
    End Sub

    Private Sub pnlAccountReceivable_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlReceivedAccruedIncome.MouseClick, lblReceivedAccruedIncome.MouseClick, txtReceivedAccruedIncome.MouseClick
        ShowCashInControl("Account_Receivable", Function() _ucYaShi_PayYanShi_Expense)
        _activeCashInCode = "OthInYaYanShiIncome"
        _ucYaShi_PayYanShi_Expense.LoadIni()
        SetSelectedMenuPanel(pnlReceivedAccruedIncome, lblReceivedAccruedIncome, txtReceivedAccruedIncome)
    End Sub

    Private Sub pnlOtherPayable_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlOtherPayable.MouseClick, lblOtherPayable.MouseClick, txtOtherPayable.MouseClick
        ShowCashInControl("Other_Payable", Function() _ucOtherPayable)
        _ucOtherPayable.LoadIni()
        SetSelectedMenuPanel(pnlOtherPayable, lblOtherPayable, txtOtherPayable)
    End Sub

    Private Sub pnlAccruedIncome_MouseClick(sender As Object, e As MouseEventArgs) Handles pnlAccruedIncome.MouseClick, lblAccruedIncome.MouseClick, txtAccruedIncome.MouseClick
        ShowCashInControl("Accrued_Income", Function() _ucAccruedIncome)
        _activeCashInCode = "YaYanShiIncome"
        _ucAccruedIncome.LoadIni()
        SetSelectedMenuPanel(pnlAccruedIncome, lblAccruedIncome, txtAccruedIncome)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If String.IsNullOrWhiteSpace(_activeCashInCode) Then
            MessageBox.Show("ငွေအဝင်အမျိုးအစား အရင်ရွေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Select Case _activeCashInCode
            Case "CInSiteBack"
                _ucReceivedOther.DoAction_Customer()
            Case "SInSiteBack"
                _ucReceivedOther.DoAction_Supplier()
            Case "StfInSiteBack"
                _ucReceivedOther.DoAction_Staff()
            Case "OthInSiteBack"
                _ucReceivedOther.DoAction_Other()
            Case "GenIncome"
                _ucOtherIncome.DoAction()
            Case "CapitalIn"
                _ucCapital.DoAction()
            Case "OthInBnk"
                _ucBankLone.DoAction()

            Case "CInSaYan"
                _ucReceivedAdvancePayment.DoAction_Customer()

            Case "SInSaYanBack"
                _ucSaYanBack.DoAction_Supplier()

            Case "OthInSaYanBack"
                _ucSaYanBack.DoAction_Other()

            Case "PrePaidIncome"
                _ucPre_received_Income.DoAction()

            Case "OthInYaYanShiIncome"
                _ucYaShi_PayYanShi_Expense.DoAction()
                '========
            Case "CInPayYanShiNote"
                _ucOtherPayable.DoAction_Customer()

            Case "SOutPayYanShiNote"
                _ucOtherPayable.DoAction_Supplier()

            Case "StaffInPayYanShiNote"
                _ucOtherPayable.DoAction_Staff()

            Case "OthInPayYanShiNote"
                _ucOtherPayable.DoAction_Other()

            Case "YaYanShiIncome"
                _ucAccruedIncome.DoAction()

            Case Else
                MessageBox.Show("ဒီငွေအဝင်အမျိုးအစားအတွက် Save Function မသတ်မှတ်ရသေးပါ။", "Cash In", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Select
    End Sub


End Class