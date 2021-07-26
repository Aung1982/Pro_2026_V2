Public Class FrmSelectVrSetup

    Private Sub Load_Xml()
        'cboComPort.Text = x_ComPort
        'cboComBRate.Text = x_BuadRate
        cboPrinterName.Text = x_PrinterName
        CboPVrSize.Text = x_CrPrintVrSize
        ChkPrintPrv.Checked = x_CrPrintPreview
        If x_A5Middle = 1 Then
            chkPrinterMiddle.Checked = True
            chkPrinterLeft.Checked = False
        Else
            chkPrinterMiddle.Checked = False
            chkPrinterLeft.Checked = True
        End If
        'txtVShopName.Text = x_SName
        'txtVSType.Text = x_SType
        'txtVSAddress.Text = x_SAddress
        'txtVSPh.Text = x_SPhNo
        'txtVSeMail.Text = x_SeMail
        'txtVSRmk.Text = x_SRemark
    End Sub

    Private Sub FrmSelectVrSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Load_Xml()
    End Sub

    Private Sub UiButton1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")

        IniFileConfig.SetKeyValue("CONFIG", "ComPort", x_ComPort)
        IniFileConfig.SetKeyValue("CONFIG", "BuadRate", x_BuadRate)
        IniFileConfig.SetKeyValue("CONFIG", "PrinterName", cboPrinterName.Text)
        'IniFileConfig.SetKeyValue("CONFIG", "VouType", CboPVrSize.Text)
        IniFileConfig.SetKeyValue("CONFIG", "A5Middle", chkPrinterMiddle.CheckState)
        IniFileConfig.SetKeyValue("CONFIG", "SName", x_SName)
        IniFileConfig.SetKeyValue("CONFIG", "SType", x_SType)
        IniFileConfig.SetKeyValue("CONFIG", "SAddress", x_SAddress)
        IniFileConfig.SetKeyValue("CONFIG", "SPhNo", x_SPhNo)
        IniFileConfig.SetKeyValue("CONFIG", "SeMail", x_SeMail)
        IniFileConfig.SetKeyValue("CONFIG", "SRemark", x_SRemark)
        IniFileConfig.SetKeyValue("CONFIG", "CrPrintVrSize", CboPVrSize.Text)
        IniFileConfig.SetKeyValue("CONFIG", "CrPrintPreview", x_CrPrintPreview)
        IniFileConfig.Save(Application.StartupPath & "\Config.ini")
        LoadIniPrintXml()
        'UCSaleSetting.U.LoadVrSetting()
        MsgBox("Update Complete")
        Me.Close()
    End Sub


End Class