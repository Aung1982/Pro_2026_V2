Imports System.Drawing.Printing
Public Class UCRptOut
    Public Shared U As UCRptOut
    Dim UC_BuySale As UCRpt_PS = New UCRpt_PS
    Dim UC_SupCust As UCSupCust = New UCSupCust
    Dim UC_InOut As UCRptInOut = New UCRptInOut
    Dim UC_Balance As UCRptBalance = New UCRptBalance
    Private GridPrinter As DataGridPrinter
    Public Shared Do_Dgv As String

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCRptOut_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub
    Public Sub InClr()
        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgCredit.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgStock.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgProfit.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub btnBuySale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        If pb_SP = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()

        'lblSale.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_BuySale, Form1.Panel_Main)
        UC_BuySale.IniClr()
        UC_BuySale.DoSle = "Sale"
        UC_BuySale.DGVSale.Visible = True
        UC_BuySale.LoadIni()
        UC_BuySale.AddCombo()
        imgSale.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub btnSupCust_Click(sender As Object, e As EventArgs) Handles lblCredit.Click
        If pb_CS = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        Form1.UCFormPanel(UC_SupCust, Form1.Panel_Main)
        UC_SupCust.DoSle = "Customer"
        UC_SupCust.DgvCust.Visible = True
        UC_SupCust.DgvCust2.Visible = True
        UC_SupCust.LoadIni()
        UC_SupCust.LblVisi(False)
        imgCredit.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub btnProfit_Click(sender As Object, e As EventArgs) Handles lblProfit.Click
        If pb_PL = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()

        'lblProfit.ForeColor = Sl_Clr
        Form1.UCFormPanel(UC_Balance, Form1.Panel_Main)
        UC_Balance.IniClr()
        UC_Balance.DoSle = "Profit"
        'UC_Balance.Std_Visi(False)
        UC_Balance.PnlProfitLoss.Visible = True
        'UC_Balance.cboMonth.Visible = True
        'UC_Balance.cboYear.Visible = True
        'UC_Balance.lblTitle.Text = UC_Balance.btnProfit.Text
        'UC_Balance.btnProfit.BackColor = Sl_MainLeft
        'UC_Balance.btnProfit.ForeColor = Color.White
        UC_Balance.LoadIni()
        imgProfit.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub btnInOut_Click(sender As Object, e As EventArgs) Handles lblStock.Click
        If pb_IO = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()

        lblStock.ForeColor = Sl_Clr

        'UC_InOut.cboAbt.DataSource = About_Table
        'UC_InOut.cboAbt.DisplayMember = "Abt"
        UC_InOut.DoSle = "In"

        Form1.UCFormPanel(UC_InOut, Form1.Panel_Main)
        UC_InOut.IniClr()
        UC_InOut.lblTitle.Text = UC_InOut.btnIn.Text
        UC_InOut.btnIn.BackColor = Sl_MainLeft
        UC_InOut.btnIn.ForeColor = Color.White
        UC_InOut.LoadIni()
        imgStock.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub


End Class
