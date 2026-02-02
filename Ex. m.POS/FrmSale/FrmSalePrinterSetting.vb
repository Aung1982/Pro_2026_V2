Public Class FrmSalePrinterSetting
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintStyle = CboPVrStyle.Text
        x_CrPrintPreview = ChkPrintPrv.Checked

        x_VrPrtCopy = ChangeNumber(txtCopy.Text)
        If x_VrPrtCopy < 1 Then
            x_VrPrtCopy = 1
        End If
        ConfigUpdate()
        VrLanCheck()
        MsgBox("Update Complete")
        Me.Close()
    End Sub
End Class