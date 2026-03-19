Imports System.IO
Imports System.Threading
Public Class UC_POut2
    Dim UC_Draft As UC_PDraft = New UC_PDraft
    Public Shared U As UC_POut2
    Dim UC_Pr2 As UC_P2 = New UC_P2
    Dim UCPVr As UC_PVr = New UC_PVr
    Public Shared lbl_SubTotal As Label
    Public Shared pnl_Purchase As Panel
    Public Shared lbl_Purchase As Label
    Public Shared Chk_Consig As CheckBox
    Public Shared Chk_PurByCury As CheckBox
    Public Shared lbl_Discount, lbl_F11 As Label

    Public Shared pnl_Draft As Panel
    Public Shared lbl_Draft As Label

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCPurchaseOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbl_SubTotal = Me.lblSubTotal

        pnl_Purchase = Me.pnlPurchase
        lbl_Purchase = Me.lblPurchase
        pnl_Draft = Me.pnlDraft
        lbl_Draft = Me.lblDraft

    End Sub
    Public Sub InClr()
        pnlPurchase.BackColor = Color.White
        pnlDraft.BackColor = Color.White
        pnlVou.BackColor = Color.White

        lblPurchase.ForeColor = Color.Black
        lblDraft.ForeColor = Color.Black
        lblVou.ForeColor = Color.Black
    End Sub
    Public Sub IniLoad()
        Chk_Consig = Me.ChkConsig
        Chk_PurByCury = Me.ChkPurByCury
        lbl_Discount = Me.lblDiscount
        lbl_F11 = Me.lblF11
        '++++++++++++++
        If is_Consigment = True And Std_Currency <> "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = True

        ElseIf is_Consigment = True And Std_Currency = "" Then
            Chk_Consig.Visible = True
            Chk_PurByCury.Visible = False

        ElseIf is_Consigment = False And Std_Currency <> "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = True
        ElseIf is_Consigment = False And Std_Currency = "" Then
            Chk_Consig.Visible = False
            Chk_PurByCury.Visible = False
        End If
        lbl_F11.Visible = True
        lbl_F11.Visible = False
        'If UC_P2.dt_Src.Rows.Count > 0 Then
        '    Chk_Consig.Enabled = False
        '    Chk_PurByCury.Enabled = False
        'Else
        '    Chk_Consig.Enabled = True
        '    Chk_PurByCury.Enabled = True
        'End If
        '++++++++++++++
        InClr()
        pnlPurchase.BackColor = Sl_Clr
        lblPurchase.ForeColor = Color.White
        RemoveHandler Chk_PurByCury.CheckedChanged, AddressOf ChkPurByCury_CheckedChanged
        RemoveHandler Chk_Consig.CheckedChanged, AddressOf ChkConsig_CheckedChanged
        RemoveHandler UC_P2.dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged

        AddHandler Chk_PurByCury.CheckedChanged, AddressOf ChkPurByCury_CheckedChanged
        AddHandler Chk_Consig.CheckedChanged, AddressOf ChkConsig_CheckedChanged
        AddHandler UC_P2.dt_Src.DefaultView.ListChanged, AddressOf Dt_ListChanged
    End Sub
    Private Sub Dt_ListChanged(sender As Object, e As ComponentModel.ListChangedEventArgs)
        'If UCPOut2 IsNot Nothing Then
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Chk_Consig.Enabled = False
            Chk_PurByCury.Enabled = False
        Else
            Chk_Consig.Enabled = True
            Chk_PurByCury.Enabled = True
        End If
        'End If
    End Sub
    Private Sub ChkConsig_CheckedChanged(sender As Object, e As EventArgs)
        If ChkConsig.Checked = True Then
            ChkPurByCury.Checked = False
        End If
    End Sub
    Private Sub ChkPurByCury_CheckedChanged(sender As Object, e As EventArgs) 'Handles ChkPurByCury.CheckedChanged
        If ChkPurByCury.Checked = True Then
            ChkConsig.Checked = False
            UC_P2.SelectedCurrency = Std_Currency
            UC_P2.lbl_CurySign.Text = Std_Currency
        Else
            UC_P2.SelectedCurrency = ""
            UC_P2.lbl_CurySign.Text = "Ks"
        End If
    End Sub
    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles lblDraft.Click
        If ChkData_Purchase() = False Then Exit Sub
        InClr()

        pnlDraft.BackColor = Sl_Clr
        lblDraft.ForeColor = Color.White
        FrmDeshboard.UCFormPanel(UC_Draft, FrmDeshboard.Panel_Main)
        UC_Draft.LoadIni()
        UC_Draft.Dgv_Draft.Visible = True
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
        Chk_Consig.Visible = False
        Chk_PurByCury.Visible = False
        lbl_F11.Visible = False
        lbl_Discount.Visible = False
        'OthClick(False)
    End Sub

    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles lblPurchase.Click
        If ChkData_Purchase() = False Then Exit Sub
        InClr()

        pnlPurchase.BackColor = Sl_Clr
        lblPurchase.ForeColor = Color.White
        FrmDeshboard.UCFormPanel(UC_Pr2, FrmDeshboard.Panel_Main)
        UC_Pr2.LoadIni()

        FrmDeshboard.Option_Select = "Purchase"
        FrmDeshboard.btnOption.Visible = True
        IniLoad()
        lbl_F11.Visible = True
        lbl_Discount.Visible = True
    End Sub

    Public Function ChkData_Purchase() As Boolean
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ဆိုင်းငံ့လုပ်မည် Press(Yes), မလုပ်ပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    Dim CName As String = ""
                    If UC_P2.lbl_CustomerName.Text = "" Then
                        Dim d2 As Integer = MessageBox.Show("ကုန်သွင်းသူအမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                        If d2 = 6 Then
                            With FrmPurchaseDraftPName
                                .ShowDialog()
                                CName = .txtSearch.Text
                            End With
                        End If
                    Else
                        CName = UC_P2.lbl_CustomerName.Text
                    End If

                    UC_P2.U.SaveDraft(CName)
                    Return True
                Case DialogResult.No
                    UC_P2.dt_Src.Rows.Clear()
                    UC_P2.Dgv.DataSource = Nothing
                    Return True
                Case Else
                    Return True
            End Select
        Else
            Return True
        End If
    End Function


    Private Sub lblReprint_Click(sender As Object, e As EventArgs) Handles lblVou.Click
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        pnlVou.BackColor = Sl_Clr
        lblVou.ForeColor = Color.White

        FrmDeshboard.UCFormPanel(UCPVr, FrmDeshboard.Panel_Main)
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
        UCPVr.LoadIni()
        Chk_Consig.Visible = False
        Chk_PurByCury.Visible = False
        lblF11.Visible = False
        lblDiscount.Visible = False
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles lblF11.Click
        FrmPurchaseDiscount.ShowDialog()
    End Sub

    Private Sub Label10_Click(sender As Object, e As EventArgs) Handles lblDiscount.Click
        FrmPurchaseDiscount.ShowDialog()
    End Sub
End Class
