Imports System.Data.SqlClient
Public Class UCSet_Shop
    Public Shared U As UCSet_Shop
    'Public Shared DoSle As String
    Public Sub New()
        InitializeComponent()
        U = Me
    End Sub
    Public Sub LoadIni()
        txtVShop.Text = x_SName

        txtSType.Text = x_SType
        txtVAddress.Text = x_SAddress
        txtVPhNo.Text = x_SPhNo
        txtVmail.Text = x_SeMail
        txtVSRmk.Text = x_SRemark

        txtSName.Text = x_ShpName
        txtSInfo.Text = x_Shpinfo
        chkDate.Checked = x_VrDate
        chkVr.Checked = x_VrNo
    End Sub
    Private Sub UCSet_Adding_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        DoSave()
    End Sub
    Private Sub DoSave()
        Dim IniFileConfig As New IniFile
        IniFileConfig.Load(Application.StartupPath & "\Config.ini")

        IniFileConfig.SetKeyValue("CONFIG", "ComPort", x_ComPort)
        IniFileConfig.SetKeyValue("CONFIG", "BuadRate", x_BuadRate)

        IniFileConfig.SetKeyValue("CONFIG", "PrinterName", x_PrinterName)
        'IniFileConfig.SetKeyValue("CONFIG", "VouType", CboPVrSize.Text)
        IniFileConfig.SetKeyValue("CONFIG", "A5Middle", x_A5Middle)

        IniFileConfig.SetKeyValue("CONFIG", "SName", txtVShop.Text)
        IniFileConfig.SetKeyValue("CONFIG", "SType", txtSType.Text)
        IniFileConfig.SetKeyValue("CONFIG", "SAddress", txtVAddress.Text)
        IniFileConfig.SetKeyValue("CONFIG", "SPhNo", txtVPhNo.Text)
        IniFileConfig.SetKeyValue("CONFIG", "SeMail", txtVmail.Text)
        IniFileConfig.SetKeyValue("CONFIG", "SRemark", txtVSRmk.Text)

        IniFileConfig.SetKeyValue("CONFIG", "CrPrintPreview", x_CrPrintPreview)
        IniFileConfig.SetKeyValue("CONFIG", "CrPrintPreview", x_CrPrintPreview)

        IniFileConfig.SetKeyValue("CONFIG", "VrDate", chkDate.Checked)
        IniFileConfig.SetKeyValue("CONFIG", "VrInVr", chkVr.Checked)
        IniFileConfig.SetKeyValue("CONFIG", "ShpName", txtSName.Text)
        IniFileConfig.SetKeyValue("CONFIG", "ShpInfo", txtSInfo.Text)

        IniFileConfig.Save(Application.StartupPath & "\Config.ini")
        LoadIniPrintXml()
    End Sub
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnStore.Click
        With FrmSpEdit
            .Text = "ဆိုင်/ဂိုထောင်"
            .DoAction = "Store"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnCounter_Click(sender As Object, e As EventArgs) Handles btnCounter.Click
        With FrmSpEdit
            .Text = "ကောင်တာ"
            .DoAction = "Counter"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnCatg_Click(sender As Object, e As EventArgs) Handles btnCatg.Click
        With FrmSpEdit
            .Text = "ကုန်ပစ္စည်း အမျိုးအစာ"
            .DoAction = "Catg"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnUnit_Click(sender As Object, e As EventArgs) Handles btnUnit.Click
        With FrmSpEdit
            .Text = "Unit"
            .DoAction = "Unit"
            .ShowDialog()
        End With
    End Sub

    Private Sub btnServices_Click(sender As Object, e As EventArgs) Handles btnServices.Click
        With FrmSpEdit
            .Text = "ဝန်ဆောင်မှု"
            .DoAction = "Service"
            .ShowDialog()
        End With
    End Sub
End Class
