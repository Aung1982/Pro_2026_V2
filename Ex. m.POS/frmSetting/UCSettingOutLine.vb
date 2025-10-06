Public Class UCSettingOutLine
    Dim UC_Shop As UCSet_Shop = New UCSet_Shop
    Dim UC_UsrAcc As UCSet_USrAcc = New UCSet_USrAcc
    Dim uc_uSRpER As UCSet_Permission = New UCSet_Permission
    Dim uc_ULog As UCSet_ULog = New UCSet_ULog
    Dim UC_Db As UCSet_Database = New UCSet_Database
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    Public Sub loadIni()
        imgShop.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

    End Sub
    Public Sub InClr()
        imgShop.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgPermission.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgRcd.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
        imgPtr.BackgroundImage = Ex.m.POS.My.Resources.sale_select_empty
    End Sub

    Private Sub UCSettingOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        InClr()

    End Sub


    Private Sub lblShopDetails_Click(sender As Object, e As EventArgs) Handles lblShopDetails.Click
        If p_Set_Info = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgShop.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

        UC_Shop.LoadIni()
        FrmDeshboard.UCFormPanel(UC_Shop, FrmDeshboard.Panel_Main)
    End Sub

    Private Sub lblPermission_Click(sender As Object, e As EventArgs) Handles lblPermission.Click
        If p_Set_Per = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgPermission.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        uc_uSRpER.LoadIni()
        FrmDeshboard.UCFormPanel(uc_uSRpER, FrmDeshboard.Panel_Main)
    End Sub
    Private Sub lblPrtVr_Click(sender As Object, e As EventArgs) Handles lblPrtVr.Click
        If p_Set_Ptr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgPtr.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        UC_SPrinter.loadIni()
        FrmDeshboard.UCFormPanel(UC_SPrinter, FrmDeshboard.Panel_Main)
    End Sub

    Private Sub lblBillRpt_Click(sender As Object, e As EventArgs) Handles lblRcd.Click
        If p_Set_Log = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        FrmDeshboard.UCFormPanel(uc_ULog, FrmDeshboard.Panel_Main)
        uc_ULog.LoadIni()
        imgRcd.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    End Sub

    Private Sub lblDb_Click(sender As Object, e As EventArgs) Handles lblDb.Click
        InClr()
        lblDb.ForeColor = Sl_MainLeft
        FrmDeshboard.UCFormPanel(UC_Db, FrmDeshboard.Panel_Main)
    End Sub
End Class
