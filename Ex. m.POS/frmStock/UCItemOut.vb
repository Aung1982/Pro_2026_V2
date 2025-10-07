Public Class UCItemOut
    Public Shared U As UCItemOut

    Dim UC_Edit As UCItemRegister = New UCItemRegister
    Dim UC_SalePrice As UCItemSetPrice = New UCItemSetPrice
    Dim UC_History As UCItemHistory = New UCItemHistory
    Dim UC_StockBalance As UCStockBalance = New UCStockBalance
    Public Shared Do_Dgv As String
    'Dim img_Sale As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Sale\sale_select.png")
    'Dim img_Empty As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\Sale\sale_select_empty.png")

    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub InClr()

        imgSH.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgItem.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty

        imgSalePrice.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgSB.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
    End Sub
    Public Sub LoadIni()
        'LoadCatg()
        InClr()
        imgItem.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'btnOption.Visible = False
        'If pr_EditQtyIn = 1 Then
        '    imgQty.BackgroundImage = img_Sale
        'ElseIf pr_Edit = 1 Then
        '    imgItem.BackgroundImage = img_Sale
        'End If
    End Sub


    Private Sub lblCust_Click(sender As Object, e As EventArgs) Handles lblItem.Click
        'If Intr_Condi = False Then
        '    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
        '    Exit Sub
        'End If

        InClr()
        imgItem.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_Edit, FrmDeshboard.Panel_Main)
        UC_Edit.LoadIni()

    End Sub

    Private Sub lblSalePrice_Click(sender As Object, e As EventArgs) Handles lblSalePrice.Click
        'If Intr_Condi = False Then
        '    MsgBox("Offline ဖြင့်ဝင်ထားသည် အသုံးပြုမရပါ။")
        '    Exit Sub
        'End If

        InClr()
        imgSalePrice.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_SalePrice, FrmDeshboard.Panel_Main)
        UC_SalePrice.LoadIni()
    End Sub

    Private Sub lblSH_Click(sender As Object, e As EventArgs) Handles lblSH.Click
        InClr()
        imgSH.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_History, FrmDeshboard.Panel_Main)
        UC_History.LoadIni()

    End Sub

    Private Sub lblSB_Click(sender As Object, e As EventArgs) Handles lblSB.Click
        InClr()
        imgSB.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        FrmDeshboard.UCFormPanel(UC_StockBalance, FrmDeshboard.Panel_Main)
        UC_StockBalance.LoadIni()
    End Sub
End Class
