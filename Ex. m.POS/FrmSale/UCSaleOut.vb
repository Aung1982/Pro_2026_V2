Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Public Class UCSaleOut
    Public Shared U As UCSaleOut
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCDraft = New UCDraft
    Dim UC_Reprint As UC_SVr = New UC_SVr
    Private _toolTip As New ToolTip()
    'Public Shared isFocSale As Boolean
    Public Shared chk_SaleFoc As CheckBox
    Public Shared lbl_Discount, lbl_F11 As Label
    'Public Shared Sl_Type As String
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info

    End Sub
    Private Sub UCSaleOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolTpLoad()
    End Sub

    Public Sub InClr()
        pnlVou.BackColor = Color.White
        pnlSale.BackColor = Color.White
        pnlDraft.BackColor = Color.White

        lblSale.ForeColor = Color.Black
        lblDraft.ForeColor = Color.Black
        lblVr.ForeColor = Color.Black
    End Sub
    Public Sub LoadIni()
        pnlSale.BackColor = Sl_Clr
        lblSale.ForeColor = Color.White

        chk_SaleFoc = Me.chkSaleFoc
        lbl_Discount = Me.lblDiscount
        lbl_F11 = Me.lblF11

        chk_SaleFoc.Checked = False
        chkSaleFoc.Checked = False
        'isFocSale = chkSaleFoc.Checked
        If is_SaleFocUsed Then
            chkSaleFoc.Visible = True
        Else
            chkSaleFoc.Visible = False
        End If
    End Sub
    'Private Sub chkSaleFoc_CheckedChanged(sender As Object, e As EventArgs) Handles chkSaleFoc.CheckedChanged
    '    isFocSale = chkSaleFoc.Checked
    'End Sub
    Private Sub btnsale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        If Intr_Condi = True Then
            If P_s_Sale = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        FrmDeshboard.Option_Select = "Sale"
        FrmDeshboard.btnOption.Visible = False
        FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
        UC_Sale.LoadSaleSetting()
        pnlSale.BackColor = Sl_Clr
        lblSale.ForeColor = Color.White

        lblDiscount.Visible = True
        lblF11.Visible = True
        If is_SaleFocUsed Then
            chkSaleFoc.Visible = True
        Else
            chkSaleFoc.Visible = False
        End If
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
    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles lblDraft.Click
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
        FrmDeshboard.UCFormPanel(UC_SaleDraft, FrmDeshboard.Panel_Main)
        UC_SaleDraft.LoadIni()
        pnlDraft.BackColor = Sl_Clr
        lblDraft.ForeColor = Color.White

        lblDiscount.Visible = False
        lblF11.Visible = False
        chk_SaleFoc.Visible = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles lblVr.Click
        If Intr_Condi = False Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        FrmDeshboard.UCFormPanel(UC_Reprint, FrmDeshboard.Panel_Main)
        FrmDeshboard.Option_Select = ""
        FrmDeshboard.btnOption.Visible = False
        'Sl_Type = "Voucher"
        UC_Reprint.LoadIni()
        pnlVou.BackColor = Sl_Clr
        lblVr.ForeColor = Color.White

        lblDiscount.Visible = False
        lblF11.Visible = False
        chk_SaleFoc.Visible = False
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles lblF11.Click, lblDiscount.Click
        FrmSaleDiscount.ShowDialog()
    End Sub
End Class
