Public Class UCSettingOutLine
    'Dim ClrWhite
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
        'lblAdding.ForeColor = Sl_MainLeft
        'If SrvCloud = "f" Then picBill.Enabled = False
    End Sub


    Private Sub lblShopDetails_Click(sender As Object, e As EventArgs) Handles lblShopDetails.Click
        If p_Set_Info = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgShop.BackgroundImage = Ex.m.POS.My.Resources.sale_select2

        UC_Shop.LoadIni()
        Form1.UCFormPanel(UC_Shop, Form1.Panel_Main)
    End Sub

    'Private Sub lblUsrAcc_Click(sender As Object, e As EventArgs)
    '    If p_Set_Ac = 0 Then
    '        MsgBox("Not Allowed!")
    '        Exit Sub
    '    End If
    '    InClr()
    '    imgUser.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    '    UC_UsrAcc.LoadIni()
    '    Form1.UCFormPanel(UC_UsrAcc, Form1.Panel_Main)
    'End Sub

    Private Sub lblPermission_Click(sender As Object, e As EventArgs) Handles lblPermission.Click
        If p_Set_Per = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgPermission.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        uc_uSRpER.LoadIni()
        Form1.UCFormPanel(uc_uSRpER, Form1.Panel_Main)
    End Sub

    'Private Sub lblUsrLog_Click(sender As Object, e As EventArgs)
    '    If p_Set_Log = 0 Then
    '        MsgBox("Not Allowed!")
    '        Exit Sub
    '    End If
    '    InClr()

    '    Form1.UCFormPanel(uc_ULog, Form1.Panel_Main)
    '    uc_ULog.DoSle = "Counter"
    '    imgUser.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
    '    uc_ULog.Dgv_Ctr.Visible = True
    'End Sub

    Private Sub lblPrtVr_Click(sender As Object, e As EventArgs) Handles lblPrtVr.Click
        If p_Set_Ptr = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()
        imgPtr.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        UC_SPrinter.loadIni()
        Form1.UCFormPanel(UC_SPrinter, Form1.Panel_Main)
    End Sub

    Private Sub lblBillRpt_Click(sender As Object, e As EventArgs) Handles lblRcd.Click
        'If p_Set_Paid = 0 Then
        '    MsgBox("Not Allowed!")
        '    Exit Sub
        'End If
        'InClr()
        'imgRcd.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        'UC_hTopup.LoadIni()
        'Form1.UCFormPanel(UC_hTopup, Form1.Panel_Main)
        If p_Set_Log = 0 Then
            MsgBox("Not Allowed!")
            Exit Sub
        End If
        InClr()

        Form1.UCFormPanel(uc_ULog, Form1.Panel_Main)
        uc_ULog.DoSle = "Counter"
        imgRcd.BackgroundImage = Ex.m.POS.My.Resources.sale_select2
        uc_ULog.Dgv_Ctr.Visible = True
    End Sub

    Private Sub lblDb_Click(sender As Object, e As EventArgs) Handles lblDb.Click
        InClr()
        lblDb.ForeColor = Sl_MainLeft
        Form1.UCFormPanel(UC_Db, Form1.Panel_Main)
    End Sub
End Class
