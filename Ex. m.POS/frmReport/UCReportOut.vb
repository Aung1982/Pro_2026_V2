Imports System.Threading

Public Class UCReportOut
    Dim U As UCReportOut
    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    Dim UCRptPS As UCPosReport = New UCPosReport
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        imgAccount.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgPOS.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        imgAccount.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub lblSale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        InClr()
        FrmDeshboard.UCFormPanel(UC_ReportAccount, FrmDeshboard.Panel_Main)
        UC_ReportAccount.LoadIni()
        imgAccount.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        InClr()
        FrmDeshboard.UCFormPanel(UCRptPS, FrmDeshboard.Panel_Main)
        UCRptPS.DGVSaleByItem.Visible = True
        UCRptPS.LoadIni()
        'UCRptPS.AddCombo()
        imgPOS.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        FrmRptOption.ShowDialog()
    End Sub
End Class
