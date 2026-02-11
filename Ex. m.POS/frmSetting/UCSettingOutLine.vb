Public Class UCSettingOutLine
    Dim UC_Shop As UCSet_Shop = New UCSet_Shop
    Dim uc_uSRpER As UCSet_Permission = New UCSet_Permission
    Dim uc_ULog As UCSet_ULog = New UCSet_ULog
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    Public Sub loadIni()

        pnlShopDetails.BackColor = Sl_Clr
        lblShopDetails.ForeColor = Color.White

        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = False
    End Sub
    Public Sub InClr()
        'imgShop.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        'imgPermission.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        'imgRcd.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty
        'imgPtr.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select_empty

        pnlShopDetails.BackColor = Color.White
        pnlPermission.BackColor = Color.White
        pnlLog.BackColor = Color.White
        pnlPrtVr.BackColor = Color.White

        lblShopDetails.ForeColor = Color.Black
        lblPermission.ForeColor = Color.Black
        lblLog.ForeColor = Color.Black
        lblPrtVr.ForeColor = Color.Black
    End Sub

    Private Sub UCSettingOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        InClr()

    End Sub


    Private Sub lblShopDetails_Click(sender As Object, e As EventArgs) Handles lblShopDetails.Click
        If P_Sett_Info = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        pnlShopDetails.BackColor = Sl_Clr
        lblShopDetails.ForeColor = Color.White

        UC_Shop.LoadIni()
        FrmDeshboard.UCFormPanel(UC_Shop, FrmDeshboard.Panel_Main)
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = False
    End Sub

    Private Sub lblPermission_Click(sender As Object, e As EventArgs) Handles lblPermission.Click
        If P_Sett_Permit = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()

        pnlPermission.BackColor = Sl_Clr
        lblPermission.ForeColor = Color.White

        uc_uSRpER.LoadIni()
        FrmDeshboard.UCFormPanel(uc_uSRpER, FrmDeshboard.Panel_Main)
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = False
    End Sub
    Private Sub lblPrtVr_Click(sender As Object, e As EventArgs) Handles lblPrtVr.Click
        If P_Sett_Ptr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()

        pnlPrtVr.BackColor = Sl_Clr
        lblPrtVr.ForeColor = Color.White

        UC_SPrinter.loadIni()
        FrmDeshboard.UCFormPanel(UC_SPrinter, FrmDeshboard.Panel_Main)
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = False
    End Sub

    Private Sub lblBillRpt_Click(sender As Object, e As EventArgs) Handles lblLog.Click
        If P_Sett_Log = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        FrmDeshboard.UCFormPanel(uc_ULog, FrmDeshboard.Panel_Main)
        uc_ULog.LoadIni()
        'imgRcd.BackgroundImage = Ex.m.POS_PRO.My.Resources.sale_select2
        pnlLog.BackColor = Sl_Clr
        lblLog.ForeColor = Color.White
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = True
    End Sub
End Class
