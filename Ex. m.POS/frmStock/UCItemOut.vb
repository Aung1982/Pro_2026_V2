Imports System.Threading

Public Class UCItemOut
    Public Shared U As UCItemOut

    Dim UC_Edit As UCRegisterItem = New UCRegisterItem
    Dim UC_SalePrice As UCItemSetPrice = New UCItemSetPrice
    Dim UC_History As UCItemHistory = New UCItemHistory
    Dim UC_StockBalance As UCStockBalance = New UCStockBalance
    Dim Do_Dgv As String

    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()
        imgSH.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgItem.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgSalePrice.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        imgSB.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        'LoadCatg()
        InClr()
        imgItem.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        'btnOption.Visible = False
        'If pr_EditQtyIn = 1 Then
        '    imgQty.BackgroundImage = img_Sale
        'ElseIf pr_Edit = 1 Then
        '    imgItem.BackgroundImage = img_Sale
        'End If
    End Sub

    Private Sub lblCust_Click(sender As Object, e As EventArgs) Handles lblItem.Click
        If P_stk_Stock = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        imgItem.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_Edit, FrmDeshboard.Panel_Main)
        UC_Edit.LoadIni()

    End Sub

    Private Sub lblSalePrice_Click(sender As Object, e As EventArgs) Handles lblSalePrice.Click
        If P_stk_Price = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        imgSalePrice.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_SalePrice, FrmDeshboard.Panel_Main)
        UC_SalePrice.LoadIni()
    End Sub

    Private Sub lblSH_Click(sender As Object, e As EventArgs) Handles lblSH.Click
        If P_stk_History = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If

        InClr()
        imgSH.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_History, FrmDeshboard.Panel_Main)
        UC_History.LoadIni()

    End Sub

    Private Sub lblSB_Click(sender As Object, e As EventArgs) Handles lblSB.Click
        If P_stk_Lgr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgSB.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_StockBalance, FrmDeshboard.Panel_Main)
        UC_StockBalance.LoadIni()
    End Sub

    Private Sub btnOption_Click(sender As Object, e As EventArgs) Handles btnOption.Click
        FrmRptOption.ShowDialog()
    End Sub
End Class
