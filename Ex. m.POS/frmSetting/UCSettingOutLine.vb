Public Class UCSettingOutLine
    'Dim ClrWhite
    Dim UC_SetAdding As UCSet_Adding = New UCSet_Adding
    Dim UC_Shop As UCSet_Shop = New UCSet_Shop
    Dim UC_UsrAcc As UCSet_USrAcc = New UCSet_USrAcc
    Dim uc_uSRpER As UCSet_Permission = New UCSet_Permission
    Dim uc_ULog As UCSet_ULog = New UCSet_ULog
    Dim UC_hTopup As UCSet_hTopup = New UCSet_hTopup
    Dim UC_Db As UCSet_Database = New UCSet_Database
    Dim UC_SPrinter As UCSet_Printer = New UCSet_Printer
    'Public Sle_Clr As Color = Color.FromArgb(51, 153, 254)
    Public Sub InClr()
        lblAdding.ForeColor = Color.White
        lblBillRpt.ForeColor = Color.White
        lblPermission.ForeColor = Color.White
        lblPrtVr.ForeColor = Color.White
        lblShopDetails.ForeColor = Color.White
        lblUsrAcc.ForeColor = Color.White
        lblUsrLog.ForeColor = Color.White
        lblDb.ForeColor = Color.White
    End Sub

    Private Sub UCSettingOutLine_Load(sender As Object, e As EventArgs) Handles Me.Load
        InClr()
        lblAdding.ForeColor = Sl_ClrM
    End Sub

    Private Sub lblAdding_Click(sender As Object, e As EventArgs) Handles lblAdding.Click
        InClr()
        UC_SetAdding.LoadIni()
        Form1.UCFormPanel(UC_SetAdding, Form1.Panel_Main)
        lblAdding.ForeColor = Sl_ClrM
    End Sub

    Private Sub lblShopDetails_Click(sender As Object, e As EventArgs) Handles lblShopDetails.Click
        InClr()
        lblShopDetails.ForeColor = Sl_ClrM
        UC_Shop.LoadIni()
        Form1.UCFormPanel(UC_Shop, Form1.Panel_Main)
    End Sub

    Private Sub lblUsrAcc_Click(sender As Object, e As EventArgs) Handles lblUsrAcc.Click
        InClr()
        lblUsrAcc.ForeColor = Sl_ClrM
        UC_UsrAcc.LoadIni()
        Form1.UCFormPanel(UC_UsrAcc, Form1.Panel_Main)
    End Sub

    Private Sub lblPermission_Click(sender As Object, e As EventArgs) Handles lblPermission.Click
        InClr()
        lblPermission.ForeColor = Sl_ClrM
        uc_uSRpER.LoadIni()
        Form1.UCFormPanel(uc_uSRpER, Form1.Panel_Main)
        'uc_uSRpER
    End Sub

    Private Sub lblUsrLog_Click(sender As Object, e As EventArgs) Handles lblUsrLog.Click
        InClr()
        lblUsrLog.ForeColor = Sl_ClrM
        uc_ULog.LoadIni()
        Form1.UCFormPanel(uc_ULog, Form1.Panel_Main)
        'uc_ULog
    End Sub

    Private Sub lblPrtVr_Click(sender As Object, e As EventArgs) Handles lblPrtVr.Click
        InClr()
        lblPrtVr.ForeColor = Sl_ClrM
        UC_SPrinter.loadIni()
        Form1.UCFormPanel(UC_SPrinter, Form1.Panel_Main)
    End Sub

    Private Sub lblBillRpt_Click(sender As Object, e As EventArgs) Handles lblBillRpt.Click
        InClr()
        lblBillRpt.ForeColor = Sl_ClrM
        UC_hTopup.LoadIni()
        Form1.UCFormPanel(UC_hTopup, Form1.Panel_Main)
    End Sub

    Private Sub lblDb_Click(sender As Object, e As EventArgs) Handles lblDb.Click
        InClr()
        lblDb.ForeColor = Sl_ClrM
        'UC_hTopup
        'UC_hTopup.LoadIni()
        Form1.UCFormPanel(UC_Db, Form1.Panel_Main)
    End Sub
End Class
