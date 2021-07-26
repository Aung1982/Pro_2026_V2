Imports System.Data.SqlClient
Imports System.Management
Imports System.IO
Public Class UCSet_Printer
    Public Shared U As UCSet_Printer
    'Public Shared xCboPrt As ComboBox
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Private Sub UCSet_Printer_Load(sender As Object, e As EventArgs) Handles Me.Load
        'xCboPrt = Me.cboPrinterName
    End Sub
    Public Sub loadIni()
        GetPrinters(cboPrinterName)
        cboComPort.Text = x_ComPort
        cboComBRate.Text = x_BuadRate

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
    End Sub
    Private Sub SaveSetting()
        x_ComPort = cboComPort.Text
        x_BuadRate = cboComBRate.Text

        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintPreview = ChkPrintPrv.Checked

        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")

        IniFileConfig.SetKeyValue("CONFIG", "ComPort", x_ComPort)
        IniFileConfig.SetKeyValue("CONFIG", "BuadRate", x_BuadRate)
        'IniFileConfig.SetKeyValue("CONFIG", "PrinterName", x_PrinterName)
        IniFileConfig.SetKeyValue("CONFIG", "VouType", x_CrPrintVrSize)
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
        'MsgBox("Update Complete")
    End Sub

    Private Sub SaveToPurchase()
        If CboPVrSize.Text = "" Or cboPrinterName.Text = "" Then
            MsgBox("Fill Vr. Size and Printer Name!")
            Exit Sub
        End If
        Dim Lbl_P() As String
        ReDim Lbl_P(8)
        Lbl_P(0) = "စုစုပေါင်း"
        Lbl_P(1) = "လျော့ငွေ"
        Lbl_P(2) = "အခွန်"
        Lbl_P(3) = "ဝန်ဆောင်ခ"
        Lbl_P(4) = "သင့်ငွေ"
        Lbl_P(5) = "စရံ / ပေးချေငွေ"
        Lbl_P(6) = "ကျန်ငွေ"
        Lbl_P(7) = "ယခင်ကျန်ငွေ"
        Lbl_P(8) = "စုစုပေါင်းကျန်ငွေ"

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(8)
        Lbl_Dta(0) = Tp2(50000)
        Lbl_Dta(1) = Tp2(5000)
        Lbl_Dta(2) = Tp2(5000)
        Lbl_Dta(3) = Tp2(10000)
        Lbl_Dta(4) = Tp2(60000)
        Lbl_Dta(5) = Tp2(60000)
        Lbl_Dta(6) = Tp2(0)
        Lbl_Dta(7) = Tp2(0)
        Lbl_Dta(8) = Tp2(0)

        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = "U Aung Aung"
        V_lbl(1) = "Pyin Oo Lwin"
        V_lbl(2) = "09966668888"
        V_lbl(3) = "No. 1"
        V_lbl(4) = Today.Date & ": " & TimeOfDay()
        V_lbl(5) = "Zin Zin"
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = "0"
        V_lbl(8) = ""

        CreateDGV_2(5)
        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(0).Cells(0).Value = "1"
        Prt_Vr_DGV_2.Rows(0).Cells(1).Value = "Description Description Description Description Description Description Description Description Description"
        Prt_Vr_DGV_2.Rows(0).Cells(2).Value = "4 pcs"
        Prt_Vr_DGV_2.Rows(0).Cells(3).Value = Tp2(12500)
        Prt_Vr_DGV_2.Rows(0).Cells(4).Value = Tp2(50000)

        Prt_Vr_DGV_2.Rows.Add()
        Prt_Vr_DGV_2.Rows(1).Cells(0).Value = "1"
        Prt_Vr_DGV_2.Rows(1).Cells(1).Value = "Description Description Description Description Description"
        Prt_Vr_DGV_2.Rows(1).Cells(2).Value = "4 pcs"
        Prt_Vr_DGV_2.Rows(1).Cells(3).Value = Tp2(12500)
        Prt_Vr_DGV_2.Rows(1).Cells(4).Value = Tp2(50000)
        Global_Print(Lbl_P, Lbl_Dta, V_lbl, 1, True, x_PrinterName, CboPVrSize.Text, "U Aung Aung")
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SaveToPurchase()
    End Sub

    Private Sub UCSet_Printer_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        SaveSetting()
    End Sub


End Class
