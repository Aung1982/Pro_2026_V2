Public Class UCReportOut
    Public Shared U As UCReportOut
    Dim UC_ReportAccount As UCReportAccount = New UCReportAccount
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        imgAccount.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgPOS.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        imgAccount.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub lblSale_Click(sender As Object, e As EventArgs) Handles lblSale.Click
        Form1.UCFormPanel(UC_ReportAccount, Form1.Panel_Main)
        UC_ReportAccount.LoadIni()
        imgAccount.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub
End Class
