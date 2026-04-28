

Imports System.Drawing.Text
Imports System.IO

Public Class FrmSelectVrSetup
    Private FontPathMap As New Dictionary(Of String, String)
    Private previewPfc As PrivateFontCollection = Nothing

    Private Sub Load_Xml()
        'LoadFontsToComboBox()
        'If cboFonts.Items.Count > 0 Then
        '    cboFonts.SelectedIndex = 0
        'End If
        lblFonts.Text = x_SName

        txtVSRmk.Text = x_SRemark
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

        If x_VrInDis = 1 Then
            chkDisInVr.Checked = True
        Else
            chkDisInVr.Checked = False
        End If

        If x_VrOneUnit = 1 Then
            chkOneUint.Checked = True
        Else
            chkOneUint.Checked = False
        End If
        'If x_VrInUnitPrice = 1 Then
        '    ChkVrInUnitPrice.Checked = True
        'Else
        '    ChkVrInUnitPrice.Checked = False
        'End If
        txtLMergin.Text = x_A5LeftMergin
        txtRMergin.Text = x_A4RightMergin
        lblFonts.Font = VouFont
        'If x_VrLabelFonts <> "" Then
        '    LoadFontsToComboBox()
        '    'Dim key As String = cboFonts.SelectedItem.ToString()
        '    If Not FontPathMap.ContainsKey(x_VrLabelFonts) Then Exit Sub
        '    ' old font dispose
        '    If VouFont IsNot Nothing Then VouFont.Dispose()
        '    If previewPfc IsNot Nothing Then previewPfc.Dispose()
        '    ' 🔑 keep PFC alive for label
        '    previewPfc = New PrivateFontCollection()
        '    previewPfc.AddFontFile(FontPathMap(x_VrLabelFonts))
        '    VouFont = New Font(previewPfc.Families(0), 10.0F, FontStyle.Regular)
        '    lblFonts.AutoSize = False
        '    lblFonts.Font = VouFont
        'End If
    End Sub
    'Private Sub LoadFontsToComboBox()
    '    Dim fontDir As String = Application.StartupPath & "\VouFonts"
    '    If Not Directory.Exists(fontDir) Then Exit Sub
    '    FontPathMap.Clear()
    '    For Each fpath In IO.Directory.GetFiles(fontDir, "*.ttf")
    '        Dim key As String = IO.Path.GetFileNameWithoutExtension(fpath)
    '        FontPathMap(key) = fpath
    '    Next
    'End Sub
    Private Sub FrmSelectVrSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Load_Xml()
        Me.ControlBox = False
    End Sub

    Private Sub UiButton1_Click(sender As Object, e As EventArgs) Handles Button3.Click
        x_SRemark = txtVSRmk.Text

        x_VrInPoint = ChkVrInPoint.Checked
        x_PrinterName = cboPrinterName.Text
        x_CrPrintVrSize = CboPVrSize.Text
        x_CrPrintStyle = CboPVrStyle.Text
        x_CrPrintPreview = ChkPrintPrv.Checked
        x_VrMyanmar = ChkVrMyanmar.Checked
        x_VrPrtCopy = ChangeNumber(txtCopy.Text)

        If chkOneUint.Checked Then
            x_VrOneUnit = 1
        Else
            x_VrOneUnit = 0
        End If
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
        'If ChkVrInUnitPrice.Checked Then
        '    x_VrInUnitPrice = 1
        'Else
        '    x_VrInUnitPrice = 0
        'End If
        x_A5LeftMergin = ChangeNumber(txtLMergin.Text)
        x_A4RightMergin = ChangeNumber(txtRMergin.Text)
        ConfigUpdate()
        VrLanCheck()
        MsgBox("Update Complete")
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCustomFontSelect.ShowDialog()
        lblFonts.Font = New Font("Pyidaungsu", 25, FontStyle.Regular)
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub


End Class