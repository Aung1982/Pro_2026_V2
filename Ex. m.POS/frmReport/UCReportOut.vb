Imports System.Threading

Public Class UCReportOut
    Dim U As UCReportOut
    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    'Dim UCRptPS As UCPosReport = New UCPosReport
    Dim UCPos_Rpt As UCPosRpt = New UCPosRpt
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
        pnlPOS.BackColor = Color.White

        lblCashBook.ForeColor = Color.Black
        lblPOS.ForeColor = Color.Black
    End Sub
    Public Sub LoadIni()
        pnlCashBook.BackColor = Sl_Clr
        lblCashBook.ForeColor = Color.White
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
    End Sub

    Private Sub lblSale_Click(sender As Object, e As EventArgs) Handles lblCashBook.Click
        InClr()
        FrmDeshboard.UCFormPanel(UC_ReportAccount, FrmDeshboard.Panel_Main)
        UC_ReportAccount.LoadIni()
        pnlCashBook.BackColor = Sl_Clr
        lblCashBook.ForeColor = Color.White
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblPOS.Click
        InClr()
        FrmDeshboard.UCFormPanel(UCPos_Rpt, FrmDeshboard.Panel_Main)
        'UCRptPS.DGVSaleByItem.Visible = True
        UCPos_Rpt.LoadIni()
        pnlPOS.BackColor = Sl_Clr
        lblPOS.ForeColor = Color.White
    End Sub
End Class
