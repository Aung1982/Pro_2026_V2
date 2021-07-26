Imports System.IO
Public Class UCSaleOut
    Public Shared U As UCSaleOut

    Dim UC_Sale As UCSale = New UCSale
    Dim UC_SaleDraft As UCSDrfTranf = New UCSDrfTranf
    Public Shared lbl_SubTotal As Label
    Public Shared lbl_Discount As TextBox
    Private _toolTip As New ToolTip()
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub ToolTpLoad()
        'Dim Info1 As String = "F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer)."

        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        'Info1 = Info1 & "."
        _toolTip.SetToolTip(lbl_Discount, "F1 (Sale Not Print),F2 (Sale and Print),F3 (Find Stock),F7 (Sale with Customer),F8 (Save Draft).")
    End Sub
    Private Sub UCSaleOut_Load(sender As Object, e As EventArgs) Handles Me.Load
        lbl_SubTotal = Me.lblSubTotal
        lbl_Discount = Me.txtDiscount
        AddHandler lbl_Discount.TextChanged, AddressOf txtCash_TextChanged
        AddHandler lbl_Discount.KeyDown, AddressOf txtBarCode_MouseDown
    End Sub
    Private Sub txtBarCode_MouseDown(sender As Object, e As KeyEventArgs) 'Handles txtBarCode.KeyDown
        Select Case e.KeyData

            Case Keys.F2
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, With Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    UC_Sale.SaveToPurchase(True)
                End If
            Case Keys.F1
                Dim d2 As Integer = MessageBox.Show("အရောင်းစာရင်းသွင်းမည်, Without Print Press(Yes)", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    UC_Sale.SaveToPurchase(False)
                End If
            Case Keys.F7
                UC_Sale.CustSale()
            Case Keys.F8
                With FrmSaleSdraftCName
                    .ShowDialog()
                    UC_Sale.SaveDraft(.txtSearch.Text)
                End With

        End Select

    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) 'Handles txtCash.TextChanged, txtDiscount.TextChanged, txtTax.TextChanged, txtSubTotal.TextChanged
        Dim SubTotal_ As Double = ChangeNumber(lbl_SubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(lbl_Discount.Text)
        Dim Total As Double = SubTotal_ - Discount_
        UCSale.tx_Total.Text = Tp(Total)
    End Sub
    Public Sub InClr()
        btnDraft.BackColor = N_Clr
        btnDraft.ForeColor = N_Clr

        btnTransfer.BackColor = N_Clr
        btnTransfer.ForeColor = N_Clr

        If Std_Currency = "" Then
            PnlExSlipter.Visible = False
            lblExlbl.Visible = False
            lblExRate.Visible = False
            PicExLogo.Visible = False
        Else
            PnlExSlipter.Visible = True
            lblExlbl.Visible = True
            lblExRate.Visible = True
            PicExLogo.Visible = True
            lblExRate.Text = CStr(Currency_Rate) & " Ks"
            Dim Path_ As String = Application.StartupPath & "\xData\xCurrency\" & Std_Currency & ".png"
            If File.Exists(Path_) Then
                PicExLogo.BackgroundImage = System.Drawing.Image.FromFile(Path_)
            End If
        End If
        cboToStore.DataSource = Store_Table
        cboToStore.DisplayMember = "Store"
    End Sub

    Private Function ChkData_Sale() As Boolean
        If UCSale.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အရောင်း စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
            Select Case result
                Case DialogResult.Cancel
                    Return False
                Case DialogResult.Yes
                    With FrmSaleSdraftCName
                        .ShowDialog()
                        UC_Sale.SaveDraft(.txtSearch.Text)
                    End With
                    'UCSale.U.SaveDraft()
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
    Private Sub btnTransfer_Click(sender As Object, e As EventArgs) Handles btnTransfer.Click
        If IsConnectedToInternet() = False Then
            MsgBox("Internet မရပါ")
            Exit Sub
        End If

        If Form1.Ctrl_Check(Form1.Panel_Main, "UCSale") = True Then
            UCSale.U.DoOther = True
            '  ChkData()
            InClr()
            OthClick(False)
            PnlTran.Visible = True
            txtRemark.Text = ""
            btnTransfer.BackColor = Sl_Clr
            btnTransfer.ForeColor = Sl_Clr
        Else
            MsgBox("အပြောင်းအရွှေ့ လုပ်မရပါ၊")
        End If
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles btnDraft.Click
        If ChkData_Sale() = False Then Exit Sub
        'UCSale.U.DoOther = True
        'ChkData()
        InClr()
        btnDraft.BackColor = Sl_Clr
        btnDraft.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_SaleDraft, Form1.Panel_Main)
        UC_SaleDraft.LoadIni()
        OthClick(False)
    End Sub

    Private Sub PictureBox6_Click(sender As Object, e As EventArgs) Handles PictureBox6.Click, Label8.Click
        FrmAddServices.ShowDialog()
    End Sub

    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        If UCSale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        With FrmSaleCustomer
            .txtSubTotal.Text = UCSaleOut.lbl_SubTotal.Text
            .txtDiscount.Text = UCSaleOut.lbl_Discount.Text
            '.txtTax.Text = tx_Tax.Text
            '.txtServices.Text = tx_SrvTotal.Text
            .txtTotal.Text = UCSale.tx_Total.Text
            .txtCash.Text = "0" ' tx_Cash.Text
            .txtRemain.Text = "0" 'tx_Reamin.Text
            '.txtPrvReamin.Text = "0"
            .txtTotalRemain.Text = "0"
            .ShowDialog()
        End With
    End Sub

    Private Sub PictureBox5_Click(sender As Object, e As EventArgs) Handles PictureBox5.Click
        FrmSelectVrSetup.ShowDialog()
    End Sub
    Public Sub OthClick(ByVal std As Boolean)
        PnlTran.Visible = std
        PnlSale.Visible = std

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Select Case cboDoType.Text
            Case "အပြောင်းအရွှေ့"
                If LoginStore = cboToStore.Text Then
                    MsgBox("ဆိုင်အမည်တူနေပါသည်!")
                    Exit Sub
                End If
                If cboToStore.Text = "" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                If cboToStore.Text = "သို့ပြောင်းရန်" Then
                    MsgBox("Select Store!")
                    Exit Sub
                End If
                UC_Sale.StoreTransfer(LoginStore, cboToStore.Text, txtRemark.Text)
                reLoad()
            Case "အပျက်စာရင်းသွင်ရန်"
                UC_Sale.UsgDmg(2, txtRemark.Text, "အပျက်စာရင်းသွင်းပြီးပါပြီ။")
                reLoad()
            Case "ဆိုင်သုံးစာရင်းသွင်းရန်"
                UC_Sale.UsgDmg(1, txtRemark.Text, "ဆိုင်သုံးစာရင်းသွင်းပြီးပါပြီ။")
                reLoad()
        End Select
    End Sub
    Private Sub reLoad()

        OthClick(True)
        PnlTran.Visible = False
        InClr()
    End Sub
    Private Sub cboDoType_TextChanged(sender As Object, e As EventArgs) Handles cboDoType.TextChanged
        If cboDoType.Text = "အပြောင်းအရွှေ့" Then
            cboToStore.Enabled = True
        Else
            cboToStore.Enabled = False
        End If
    End Sub
End Class
