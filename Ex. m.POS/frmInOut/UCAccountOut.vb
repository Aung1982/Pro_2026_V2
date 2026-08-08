Imports System.Threading

Public Class UCAccountOut
    Public Shared U As UCAccountOut

    Dim UC_Sale As UCSale = New UCSale
    Dim UC_CashAccount As UCCashAccount = New UCCashAccount
    Dim UC_CreditDebit As UCDebitCredit = New UCDebitCredit
    Dim UC_CashBook As UCCashBook = New UCCashBook
    Dim UC_LedgerRecord As UCLedgerRecord = New UCLedgerRecord
    Dim UC_GenrealLedger As UCGenrealLedger = New UCGenrealLedger
    Dim UC_FixedAssets As UCFixedAssets = New UCFixedAssets
    Private _toolTip As New ToolTip()
    Public Shared Sl_Type As String
    Public Shared Do_Dgv As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        pnlCashBook.BackColor = Color.White
        pnlTril.BackColor = Color.White
        pnlLedger.BackColor = Color.White
        pnlCredit.BackColor = Color.White
        pnlFixed.BackColor = Color.White

        lblCashBook.ForeColor = Color.Black
        lblTril.ForeColor = Color.Black
        lblLedger.ForeColor = Color.Black
        lblCredit.ForeColor = Color.Black
        lblFixed.ForeColor = Color.Black

        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
    End Sub

    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                    If d2 = 6 Then
                        With FrmSaleSdraftCName
                            .ShowDialog()
                            CName = .txtSearch.Text
                        End With
                    End If
                    UC_Sale.SaveDraft(CName, 0, ChangeNumber(UC_Sale.CustID))
                    Return True
                Case DialogResult.No
                    UCSale.dt_Src.Rows.Clear()
                    UCSale.SDgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function

    Private Sub lblCashBook_Click(sender As Object, e As EventArgs) Handles lblCashBook.Click
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_CashBook, FrmDeshboard.Panel_Main)
        UC_CashBook.LoadIni()

        pnlCashBook.BackColor = Sl_Clr
        lblCashBook.ForeColor = Color.White
    End Sub

    Private Sub lblTril_Click(sender As Object, e As EventArgs) Handles lblTril.Click
        If P_Rpt_Tri = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_GenrealLedger, FrmDeshboard.Panel_Main)
        UC_GenrealLedger.LoadIni()

        pnlTril.BackColor = Sl_Clr
        lblTril.ForeColor = Color.White
    End Sub

    Private Sub lblCredit_Click(sender As Object, e As EventArgs) Handles lblCredit.Click
        If P_Acc_Credit = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_CreditDebit, FrmDeshboard.Panel_Main)
        UC_CreditDebit.LoadIni()

        pnlCredit.BackColor = Sl_Clr
        lblCredit.ForeColor = Color.White
    End Sub

    Private Sub lblLedger_Click(sender As Object, e As EventArgs) Handles lblLedger.Click
        'If P_Acc_Credit = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        InClr()
        FrmDeshboard.UCFormPanel(UC_LedgerRecord, FrmDeshboard.Panel_Main)
        UC_LedgerRecord.LoadIni()
        pnlLedger.BackColor = Sl_Clr
        lblLedger.ForeColor = Color.White
    End Sub
    Private Sub lblFixed_Click(sender As Object, e As EventArgs) Handles lblFixed.Click
        'If P_Acc_Credit = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        InClr()
        FrmDeshboard.UCFormPanel(UC_FixedAssets, FrmDeshboard.Panel_Main)
        UC_FixedAssets.LoadIni()
        pnlFixed.BackColor = Sl_Clr
        lblFixed.ForeColor = Color.White
    End Sub
End Class
