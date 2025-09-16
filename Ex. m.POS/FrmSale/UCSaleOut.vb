Imports System.Drawing.Printing
Imports System.IO
Public Class UCSaleOut
    Public Shared U As UCSaleOut
    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCDraft = New UCDraft
    Dim UC_Reprint As UC_SVr = New UC_SVr
    Dim UC_Credit As UCCredit = New UCCredit
    Private _toolTip As New ToolTip()
    Public Shared Sl_Type As String
    Public Shared Do_Dgv As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        '_toolTip.SetToolTip(lbl_Discount, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
        '_toolTip.SetToolTip(lbl_DisP, "ENTER (Set Discount),F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub UCSaleOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolTpLoad()
        'If St_BankCash = 1 Then
        '    SetBank = chkBankSale.Checked
        'Else
        '    SetBank = False
        'End If
    End Sub
    'Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) 'Handles txtBarCode.KeyDown
    '    Select Case e.KeyData
    '        Case Keys.F11
    '            If St_BankCash = 1 Then
    '                If SetBank = True Then
    '                    UCSaleOut.U.chkBankSale.Checked = False
    '                Else
    '                    UCSaleOut.U.chkBankSale.Checked = True
    '                End If
    '            Else
    '                UCSaleOut.U.chkBankSale.Checked = False
    '            End If
    '        Case Keys.F2
    '            Dim v_Change As String = ""
    '            Dim V_Cash As String = ""
    '            Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                Dim CashTp As String = "CASH"
    '                Dim C_Name As String = ""
    '                Dim C_Address As String = ""
    '                Dim C_Ph As String = ""
    '                If UCSaleOut.SetBank = True And St_BankCash = 1 Then
    '                    With FrmSetBankAcc
    '                        .grpSale.Enabled = True
    '                        .ShowDialog()
    '                        If .cBank <> "" Then
    '                            CashTp = .cBank
    '                        End If
    '                        C_Name = .txtName.Text
    '                        C_Address = .txtAddress.Text
    '                        C_Ph = .txtPhNo.Text
    '                    End With
    '                Else
    '                    If x_VrInChange = True Then
    '                        With FrmSaleVrChange
    '                            .txtTotal.Text = UCSale.tx_Total.Text
    '                            .txtCash.Text = UCSale.tx_Total.Text
    '                            .ShowDialog()
    '                            v_Change = Tp2(ChangeNumber(.txtChange.Text))
    '                            V_Cash = Tp2(ChangeNumber(.txtCash.Text))
    '                            C_Name = .txtName.Text
    '                            C_Address = .txtAddress.Text
    '                            C_Ph = .txtPhNo.Text
    '                        End With
    '                    End If
    '                End If

    '                UC_Sale.SaveToPurchase(True, CashTp, v_Change, V_Cash, C_Name, C_Ph, C_Address)
    '            End If
    '        Case Keys.F1
    '            Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                Dim CashTp As String = "CASH"
    '                Dim C_Name As String = ""
    '                Dim C_Address As String = ""
    '                Dim C_Ph As String = ""
    '                If UCSaleOut.SetBank = True And St_BankCash = 1 Then
    '                    With FrmSetBankAcc
    '                        .grpSale.Enabled = True
    '                        .ShowDialog()
    '                        If .cBank <> "" Then
    '                            CashTp = .cBank
    '                        End If
    '                        C_Name = .txtName.Text
    '                        C_Address = .txtAddress.Text
    '                        C_Ph = .txtPhNo.Text
    '                    End With
    '                End If
    '                UC_Sale.SaveToPurchase(False, CashTp, "", "", C_Name, C_Ph, C_Address)
    '            End If
    '        Case Keys.F7
    '            UC_Sale.CustSale()
    '        Case Keys.F8
    '            Dim CName As String = ""
    '            Dim d2 As Integer = MessageBox.Show("ဖေါက်သည်အမည် ထည့်မည်။", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
    '            If d2 = 6 Then
    '                With FrmSaleSdraftCName
    '                    .ShowDialog()
    '                    CName = .txtSearch.Text
    '                End With
    '            End If
    '            UC_Sale.SaveDraft(CName)
    '        Case Keys.Enter
    '            Dim Discount_ As Double = 0
    '            Dim SubTotal_ As Double = ChangeNumber(lbl_SubTotal.Text)
    '            Dim DisRate As Double '= (100 * Discount_) / SubTotal_
    '            Dim btn As TextBox = sender
    '            If btn.Name = "txtDiscount" Then
    '                Discount_ = ChangeNumber(lbl_Discount.Text)
    '                DisRate = (100 * Discount_) / SubTotal_
    '            Else
    '                DisRate = ChangeNumber(lbl_DisP.Text)
    '                Discount_ = (SubTotal_ * DisRate) / 100
    '            End If
    '            Dim Total As Double = SubTotal_ - Discount_
    '            For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
    '                With UCSale.dt_Src.Rows(i)
    '                    .Item("Discount") = DisRate
    '                End With
    '            Next
    '            UC_Sale.AddingToDgv()
    '    End Select
    'End Sub
    Public Sub InClr()
        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgDraft.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgVr.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgCredit.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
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
        'cboToStore.DataSource = Store_TableForTransfer
        'cboToStore.DisplayMember = "Store"

        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'lblSale.ForeColor = Sl_Clr

        'If St_BankCash = 1 Then
        '    chkBankSale.Visible = True
        '    SetBank = chkBankSale.Checked
        'Else
        '    chkBankSale.Visible = False
        '    SetBank = False
        'End If
    End Sub
    Private Sub btnsale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        If Intr_Condi = True Then
            If ps_Sale = 0 Then
                MsgBox("Not Allowed!")
                Exit Sub
            End If
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        Sl_Type = "Sale"
        Form1.UCFormPanel(UC_Sale, Form1.Panel_Main)
        UC_Sale.LoadSaleSetting()
        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

    End Sub

    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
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
    Private Sub btnTransfer_Click(sender As Object, e As EventArgs) Handles lblCredit.Click
        'If ps_Transfer = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        'If Intr_Condi = False And SrvCloud = "c" Then
        '    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
        '    Exit Sub
        'End If
        'If Form1.Ctrl_Check(Form1.Panel_Main, "UCSale") = True Then
        '    UCSale.U.DoOther = True
        '    InClr()
        '    imgCredit.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'Else
        '    MsgBox("အပြောင်းအရွှေ့ လုပ်မရပါ၊")
        'End If

        If SrvCloud = "c" And Intr_Condi = True Then
            'If ps_Draft = 0 Then
            '    MsgBox("Not Allowed!")
            '    Exit Sub
            'End If
        End If
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        imgCredit.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        Sl_Type = "Draft"
        Form1.UCFormPanel(UC_Credit, Form1.Panel_Main)
        UC_Credit.LoadIni()
        btnOption.Visible = False
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles lblDraft.Click
        If SrvCloud = "c" And Intr_Condi = True Then
            'If ps_Draft = 0 Then
            '    MsgBox("Not Allowed!")
            '    Exit Sub
            'End If
        End If
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()
        Sl_Type = "Draft"
        Form1.UCFormPanel(UC_SaleDraft, Form1.Panel_Main)
        UC_SaleDraft.LoadIni()
        imgDraft.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        btnOption.Visible = True
        '##############

    End Sub

    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles lblVr.Click
        'If ps_rePrint = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Sale() = False Then Exit Sub
        InClr()

        Form1.UCFormPanel(UC_Reprint, Form1.Panel_Main)
        UC_Reprint.LoadIni()

        imgVr.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

    End Sub



    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        'FrmSsOption.ShowDialog()
        If Sl_Type = "Draft" Then
            FrmDraftOption.ShowDialog()
        Else
            FrmSsOption.ShowDialog()
        End If
    End Sub

End Class
