Public Class FrmSelectVrSetup

    Private Sub Load_Xml()
        ChkVrInPoint.Checked = x_VrInPoint
        cboPrinterName.Text = x_PrinterName
        CboPVrSize.Text = x_CrPrintVrSize
        ChkPrintPrv.Checked = x_CrPrintPreview
        ChkVrMyanmar.Checked = x_VrMyanmar
        txtCopy.Text = x_VrPrtCopy
        CboPVrStyle.Text = x_CrPrintStyle
        ChkVrInChange.Checked = x_VrInChange

        If x_A5Middle = 1 Then
            chkPrinterMiddle.Checked = True
            chkPrinterLeft.Checked = False
        Else
            chkPrinterMiddle.Checked = False
            chkPrinterLeft.Checked = True
        End If

        'x_A5LineHide,x_A5SignHide,x_3inSlipinNo
        If x_A5LineHide = 1 Then
            chkA45Line.Checked = True
        Else
            chkA45Line.Checked = False
        End If
        If x_A5SignHide = 1 Then
            chkA45Sign.Checked = True
        Else
            chkA45Sign.Checked = False
        End If
        If x_3inSlipinNo = 1 Then
            chkSlip3InNo.Checked = True
        Else
            chkSlip3InNo.Checked = False
        End If
        'is_VrInDis
        If x_VrInDis = 1 Then
            chkDisInVr.Checked = True
        Else
            chkDisInVr.Checked = False
        End If
        If x_VrInDeliRmk = 1 Then
            ChkVrInRemark.Checked = True
        Else
            ChkVrInRemark.Checked = False
        End If
        txtLMergin.Text = x_A5LeftMergin
    End Sub

    Private Sub FrmSelectVrSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Load_Xml()
    End Sub

    Private Sub UiButton1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_VrInPoint = ChkVrInPoint.Checked
        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintStyle = CboPVrStyle.Text
        x_CrPrintPreview = ChkPrintPrv.Checked
        x_VrMyanmar = ChkVrMyanmar.Checked
        x_VrPrtCopy = ChangeNumber(txtCopy.Text)
        If x_VrPrtCopy < 1 Then
            x_VrPrtCopy = 1
        End If
        x_VrInChange = ChkVrInChange.Checked
        '### New
        If chkDisInVr.Checked Then
            x_VrInDis = 1
        Else
            x_VrInDis = 0
        End If
        If chkSlip3InNo.Checked Then
            x_3inSlipinNo = 1
        Else
            x_3inSlipinNo = 0
        End If
        If chkA45Sign.Checked Then
            x_A5SignHide = 1
        Else
            x_A5SignHide = 0
        End If
        If chkA45Line.Checked Then
            x_A5LineHide = 1
        Else
            x_A5LineHide = 0
        End If
        If chkPrinterMiddle.Checked Then
            x_A5Middle = True
        Else
            x_A5Middle = False
        End If
        If ChkVrInRemark.Checked Then
            x_VrInDeliRmk = 1
        Else
            x_VrInDeliRmk = 0
        End If
        x_A5LeftMergin = ChangeNumber(txtLMergin.Text)
        '### End
        ConfigUpdate() '

        VrLanCheck()

        MsgBox("Update Complete")
        Me.Close()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub
End Class