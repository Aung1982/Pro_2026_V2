Imports System.IO
Public Class UC_POut2
    Dim UC_SupByOne As UC_PSup2 = New UC_PSup2
    Dim UC_Draft As UC_PDraft = New UC_PDraft
    Dim UC_Pr2 As UC_P2 = New UC_P2
    Dim UCPVr As UC_PVr = New UC_PVr
    Public Shared U As UC_POut2
    Public Shared lbl_SubTotal As Label
    Public Shared Sl_Type As String
    Public Shared UC_Supplier As UCSupplierCredit = New UCSupplierCredit
    Public Shared btn_Purchase, btn_Draft, btn_Supplier, img_Vr As PictureBox
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCPurchaseOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load

        lbl_SubTotal = Me.lblSubTotal
        'ToolTpLoad()
        btn_Purchase = Me.btnPurchase
        btn_Draft = Me.btnDraft
        btn_Supplier = Me.btnSupplier
        img_Vr = Me.imgVr
    End Sub
    Public Sub InClr()
        btn_Purchase.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        btn_Draft.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        btn_Supplier.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        img_Vr.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
    End Sub
    Public Sub IniLoad()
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
        btn_Purchase.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        btnOption.Visible = True
    End Sub

    Private Sub btnDraft_Click(sender As Object, e As EventArgs) Handles lblDraft.Click
        If pp_Draft = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btn_Draft.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        Form1.UCFormPanel(UC_Draft, Form1.Panel_Main)
        UC_Draft.LoadIni()
        UC_Draft.Dgv_Draft.Visible = True
        Sl_Type = "Draft"
        OthClick(False)
        btnOption.Visible = True
    End Sub

    Private Sub btnSupplier_Click(sender As Object, e As EventArgs) Handles lblSup.Click
        If pp_Supplier = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btn_Supplier.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        OthClick(False)
        Form1.UCFormPanel(UC_Supplier, Form1.Panel_Main)
        UC_Supplier.LoadIni()
        btnOption.Visible = False
    End Sub
    Private Sub btnPurchase_Click(sender As Object, e As EventArgs) Handles lblPurchase.Click
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        btn_Purchase.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'lblPurchase.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Pr2, Form1.Panel_Main)
        UC_Pr2.LoadIni()
        OthClick(True)
        Sl_Type = "Purchase"
        btnOption.Visible = True
    End Sub
    Public Sub OthClick(ByVal std As Boolean)
        lblExRate.Visible = std
        PicExLogo.Visible = std
    End Sub
    Public Function ChkData_Purchase() As Boolean
        If UC_P2.dt_Src.Rows.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("အဝယ်တွင် စာရင်းသွင်းရန် Data များရှိနေပါသည်။ ခဏသိမ်းမည် Press(Yes), မသိမ်းပါ (No) , ဒီအတိုင်းရှိနေမည် Cancel!", "Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation)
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
    Private Sub PicExLogo_Click(sender As Object, e As EventArgs) Handles PicExLogo.Click
        FrmSetExRate.ShowDialog()
        lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub
    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        If Sl_Type = "Draft" Then
            FrmPDraftOption.ShowDialog()
        Else
            FrmPurchaseOption.ShowDialog()
        End If
    End Sub
    Private Sub lblReprint_Click(sender As Object, e As EventArgs) Handles lblReprint.Click
        If Intr_Condi = False And SrvCloud = "c" Then
            MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
            Exit Sub
        End If
        If ChkData_Purchase() = False Then Exit Sub
        InClr()
        img_Vr.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        Form1.UCFormPanel(UCPVr, Form1.Panel_Main)
        UCPVr.LoadIni()
        btnOption.Visible = False
    End Sub
End Class
