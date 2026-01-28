Imports System.Threading

Public Class UCAccountOut
    Public Shared U As UCAccountOut

    Dim UC_Sale As UCSale = New UCSale
    Dim UC_CashAccount As UCCashAccount = New UCCashAccount
    Dim UC_CreditAll As UCCreditAll = New UCCreditAll
    Dim UC_CashBook As UCCashBook = New UCCashBook
    Dim UC_GenrealLedger As UCGenrealLedger = New UCGenrealLedger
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
        imgCashBook.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgFix.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        btnCredit.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        btnCA.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty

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

    Private Sub btnOption_Click(sender As Object, e As EventArgs)
        'If Sl_Type = "Draft" Then
        '    FrmDraftOption.ShowDialog()
        'Else
        '    FrmSsOption.ShowDialog()
        'End If
    End Sub


    Private Sub lblCashBook_Click(sender As Object, e As EventArgs) Handles lblCashBook.Click
        If P_Acc_CB = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_CashBook, FrmDeshboard.Panel_Main)
        UC_CashBook.LoadIni()
        imgCashBook.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub lblFix_Click(sender As Object, e As EventArgs) Handles lblFix.Click
        If P_Acc_Lgr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_GenrealLedger, FrmDeshboard.Panel_Main)
        UC_GenrealLedger.LoadIni()
        imgFix.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub lblCredit_Click(sender As Object, e As EventArgs) Handles lblCredit.Click
        If P_Acc_Credit = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_CreditAll, FrmDeshboard.Panel_Main)
        UC_CreditAll.LoadIni()
        btnCredit.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub lblCA_Click(sender As Object, e As EventArgs) Handles lblCA.Click
        If P_Acc_CA = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        FrmDeshboard.UCFormPanel(UC_CashAccount, FrmDeshboard.Panel_Main)
        UC_CashAccount.LoadIni()
        btnCA.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub
End Class
