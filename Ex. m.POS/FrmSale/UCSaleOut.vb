Imports System.Drawing.Printing
Imports System.IO
Imports System.Threading
Public Class UCSaleOut
    Public Shared U As UCSaleOut
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCDraft = New UCDraft
    Dim UC_Reprint As UC_SVr = New UC_SVr
    Private _toolTip As New ToolTip()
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
        imgSale.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgDraft.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgVr.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        If Std_Currency = "" Then
            lblExRate.Visible = False
            PicExLogo.Visible = False
        Else
            lblExRate.Visible = True
            PicExLogo.Visible = True
            lblExRate.Text = CStr(Currency_Rate) & " Ks"
            Dim Path_ As String = Application.StartupPath & "\xData\xCurrency\" & Std_Currency & ".png"
            If File.Exists(Path_) Then
                PicExLogo.BackgroundImage = System.Drawing.Image.FromFile(Path_)
            End If
        End If

        imgSale.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        'lblSale.ForeColor = Sl_Clr

        If Selected_SalePerson = "" Then
            lblSalerName.Text = ""
        Else
            lblSalerName.Text = Selected_SalePerson
        End If
    End Sub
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
        FrmDeshboard.btnOption.Visible = True
        FrmDeshboard.UCFormPanel(UC_Sale, FrmDeshboard.Panel_Main)
        UC_Sale.LoadSaleSetting()
        imgSale.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2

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
        imgDraft.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2

        '##############

    End Sub

    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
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
        imgVr.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub btnOption_Click_1(sender As Object, e As EventArgs) Handles btnOption.Click
        FrmSelectSalePerson.ShowDialog()
        If Selected_SalePerson = "" Then
            lblSalerName.Text = ""
        Else
            lblSalerName.Text = Selected_SalePerson
        End If
    End Sub

    'Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
    '    If Sl_Type = "Sale" Then
    '        FrmSsOption.ShowDialog()
    '    Else
    '        FrmRptOption.ShowDialog()
    '    End If
    'End Sub

End Class
