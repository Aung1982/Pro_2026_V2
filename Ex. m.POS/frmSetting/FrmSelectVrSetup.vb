Imports System.Drawing.Text
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class FrmSelectVrSetup
    'Private pfc As New PrivateFontCollection
    'Private FontMap As New Dictionary(Of String, FontFamily)

    'Private Sub LoadFontsToComboBox()

    '    Dim fontDir As String = Application.StartupPath & "\VouFonts"
    '    If Not Directory.Exists(fontDir) Then Exit Sub
    '    cboFonts.Items.Clear()
    '    FontMap.Clear()

    '    ' ❌ pfc = New PrivateFontCollection()  ← ဒီလို မလုပ်တော့

    '    For Each f As String In Directory.GetFiles(fontDir, "*.ttf")
    '        Try
    '            pfc.AddFontFile(f)
    '            Dim fam As FontFamily = pfc.Families(pfc.Families.Length - 1)

    '            cboFonts.Items.Add(fam.Name)
    '            FontMap(fam.Name) = fam

    '        Catch ex As Exception
    '        End Try
    '    Next

    'End Sub

    'Private Sub cboFonts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFonts.SelectedIndexChanged
    '    Dim fname As String = cboFonts.SelectedItem.ToString()
    '    If FontMap.ContainsKey(fname) Then
    '        Dim f As New Font(FontMap(fname), 10, FontStyle.Regular)
    '        cboFonts.Font = f
    '        lblFonts.Font = f
    '    End If
    'End Sub
    'Private Sub cboFonts_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboFonts.DrawItem
    '    If e.Index < 0 Then Exit Sub
    '    Dim fname As String = cboFonts.Items(e.Index).ToString()
    '    Dim f As Font
    '    If FontMap.ContainsKey(fname) Then
    '        f = New Font(FontMap(fname), 9)
    '    Else
    '        f = Me.Font
    '    End If
    '    e.DrawBackground()
    '    e.Graphics.DrawString(fname, f, Brushes.Black, e.Bounds)
    '    e.DrawFocusRectangle()
    'End Sub


    Private Sub Load_Xml()
        'LoadFontsToComboBox()
        'If cboFonts.Items.Count > 0 Then
        '    cboFonts.SelectedIndex = 0
        'End If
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
        If x_VrInUnitPrice = 1 Then
            ChkVrInUnitPrice.Checked = True
        Else
            ChkVrInUnitPrice.Checked = False
        End If
        txtLMergin.Text = x_A5LeftMergin
        txtRMergin.Text = x_A4RightMergin
    End Sub

    Private Sub FrmSelectVrSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
        Load_Xml()
    End Sub

    Private Sub UiButton1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_SRemark = txtVSRmk.Text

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
        If ChkVrInUnitPrice.Checked Then
            x_VrInUnitPrice = 1
        Else
            x_VrInUnitPrice = 0
        End If
        x_A5LeftMergin = ChangeNumber(txtLMergin.Text)
        x_A4RightMergin = ChangeNumber(txtRMergin.Text)
        ConfigUpdate()
        VrLanCheck()
        MsgBox("Update Complete")
        Me.Close()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmCustomFontSelect.ShowDialog()
    End Sub
End Class