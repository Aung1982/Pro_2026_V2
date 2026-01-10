Imports System.Drawing.Text
Imports System.IO
Imports System.Windows.Input

Public Class FrmCustomFontSelect
    'Private FontPathMap As New Dictionary(Of String, String)
    'Private previewPfc As PrivateFontCollection = Nothing
    'Private previewFont As Font = Nothing
    'Private Sub LoadFontsToComboBox()
    '    Dim fontDir As String = Application.StartupPath & "\VouFonts"
    '    If Not Directory.Exists(fontDir) Then Exit Sub

    '    cboFonts.Items.Clear()
    '    FontPathMap.Clear()

    '    For Each fpath In IO.Directory.GetFiles(fontDir, "*.ttf")
    '        Dim key As String = IO.Path.GetFileNameWithoutExtension(fpath)

    '        cboFonts.Items.Add(key)
    '        FontPathMap(key) = fpath
    '    Next
    'End Sub

    'Private Function IsFontInstalled(fontName As String) As Boolean
    '    For Each fam As FontFamily In FontFamily.Families
    '        If fam.Name.Equals(fontName, StringComparison.OrdinalIgnoreCase) Then
    '            Return True
    '        End If
    '    Next
    '    Return False
    'End Function
    'Private Sub cboFonts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFonts.SelectedIndexChanged
    '    If cboFonts.SelectedItem Is Nothing Then Exit Sub

    '    Dim key As String = cboFonts.SelectedItem.ToString()
    '    If Not FontPathMap.ContainsKey(key) Then Exit Sub

    '    cboFonts.Items.Add(key)

    '    ' optional: mark not installed
    '    If Not IsFontInstalled(key) Then
    '        Button1.Enabled = True
    '    Else
    '        Button1.Enabled = False
    '    End If

    '    ' old font dispose
    '    'If previewFont IsNot Nothing Then previewFont.Dispose()
    '    'If previewPfc IsNot Nothing Then previewPfc.Dispose()

    '    '' 🔑 keep PFC alive for label
    '    'previewPfc = New PrivateFontCollection()
    '    'previewPfc.AddFontFile(FontPathMap(key))
    '    previewFont = New Font(key, 14.0F, FontStyle.Regular)

    '    lblFonts.AutoSize = False
    '    lblFonts.Font = previewFont
    'End Sub

    Private Sub cboFonts_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboFonts.DrawItem
        If e.Index < 0 Then Exit Sub
        Dim key As String = cboFonts.Items(e.Index).ToString()
        ' background
        e.DrawBackground()

        Dim drawFont As Font = New Font(key, 9.0F, FontStyle.Regular)
        e.Graphics.DrawString(key, drawFont, Brushes.Black, e.Bounds)

        'Dim drawFont As Font = Me.Font   ' fallback
        ' 🔑 LOCAL font load (NO SHARE)
        'If FontPathMap.ContainsKey(key) Then
        '    Try
        '        Using localPfc As New Drawing.Text.PrivateFontCollection
        '            localPfc.AddFontFile(FontPathMap(key))
        '            ' Create NEW font just for this draw
        '            drawFont = New Font(localPfc.Families(0), 9.0F, FontStyle.Regular)
        '            e.Graphics.DrawString(key, drawFont, Brushes.Black, e.Bounds)
        '        End Using
        '    Catch ex As Exception
        '        ' fallback
        '        e.Graphics.DrawString(key, Me.Font, Brushes.Black, e.Bounds)
        '    End Try
        'Else
        '    e.Graphics.DrawString(key, Me.Font, Brushes.Black, e.Bounds)
        'End If
        e.DrawFocusRectangle()
    End Sub
    Private Sub LoadInstalledFonts()
        cboFonts.Items.Clear()
        Dim installed As New InstalledFontCollection()
        For Each fam As FontFamily In installed.Families
            cboFonts.Items.Add(fam.Name)
        Next
        cboFonts.Sorted = True
        ' default
        'If cboFonts.Items.Contains("Pyidaungsu") Then
        '    cboFonts.SelectedItem = "Pyidaungsu"
        'ElseIf cboFonts.Items.Count > 0 Then
        '    cboFonts.SelectedIndex = 0
        'End If
    End Sub

    Private Sub FrmCustomFontSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        'LoadFontsToComboBox()
        'For Each fpath In FontPathMap
        '    Dim key As String = IO.Path.GetFileNameWithoutExtension(fpath)
        '    cboFonts.Items.Add(fpath)
        'Next
        'Button1.Enabled = False
        'cboFonts.Items.Clear()
        'For Each kv In FontPathMap
        '    Dim displayName As String = kv.Key        ' file name (without .ttf)
        '    Dim filePath As String = kv.Value         ' full path
        '    cboFonts.Items.Add(displayName)
        'Next
        'cboFonts.Text = x_VrLabelFonts

        LoadInstalledFonts()
        LoadFontSizes()
        If x_VrLabelFonts = "" Or x_VrLabelFontsStyle = "" Or x_VrLabelFontsSize = "" Then
            Exit Sub
        Else

            If cboFonts.Items.Contains(x_VrLabelFonts) Then
                cboFonts.SelectedItem = x_VrLabelFonts
            End If
            If cboFontStyle.Items.Contains(x_VrLabelFontsStyle) Then
                cboFontStyle.SelectedItem = x_VrLabelFontsStyle
            End If

            If cboFontSize.Items.Contains(CSng(ChangeNumber(x_VrLabelFontsSize))) Then
                cboFontSize.SelectedItem = CSng(ChangeNumber(x_VrLabelFontsSize))
            End If
        End If
    End Sub
    Private Sub LoadFontStyles(fontName As String)
        cboFontStyle.Items.Clear()
        Dim fam As New FontFamily(fontName)
        If fam.IsStyleAvailable(FontStyle.Regular) Then cboFontStyle.Items.Add("Regular")
        If fam.IsStyleAvailable(FontStyle.Bold) Then cboFontStyle.Items.Add("Bold")
        If fam.IsStyleAvailable(FontStyle.Italic) Then cboFontStyle.Items.Add("Italic")
        If fam.IsStyleAvailable(FontStyle.Bold Or FontStyle.Italic) Then cboFontStyle.Items.Add("BoldItalic")
        cboFontStyle.SelectedIndex = 0
    End Sub
    Private Sub LoadFontSizes()
        cboFontSize.Items.Clear()
        Dim sizes = {8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 30}
        For Each s In sizes
            cboFontSize.Items.Add(s)
        Next
        cboFontSize.SelectedItem = 10
    End Sub
    Private Sub cboFontName_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cboFonts.SelectedIndexChanged
        LoadFontStyles(cboFonts.Text)
        ApplyPreviewFont()
    End Sub

    Private Sub cboFontStyle_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cboFontStyle.SelectedIndexChanged
        ApplyPreviewFont()
    End Sub

    Private Sub cboFontSize_SelectedIndexChanged(sender As Object, e As EventArgs) _
    Handles cboFontSize.SelectedIndexChanged
        ApplyPreviewFont()
    End Sub
    Private Sub ApplyPreviewFont()
        Try
            If cboFonts.SelectedItem Is Nothing Then Exit Sub
            If cboFontStyle.SelectedItem Is Nothing Then Exit Sub
            If cboFontSize.SelectedItem Is Nothing Then Exit Sub

            Dim style As FontStyle = FontStyle.Regular

            Select Case cboFontStyle.Text
                Case "Bold" : style = FontStyle.Bold
                Case "Italic" : style = FontStyle.Italic
                Case "BoldItalic" : style = FontStyle.Bold Or FontStyle.Italic
            End Select

            Dim f As New Font(cboFonts.Text, CSng(cboFontSize.Text), style, GraphicsUnit.Point)
            'x_VrLabelFonts = cboFonts.Text
            'x_VrLabelFontsStyle = cboFontStyle.Text
            'x_VrLabelFontsSize = CSng(cboFontSize.Text)
            VouFont = f
            lblFonts.AutoSize = False
            lblFonts.Font = f
            'lblFonts.Text = "မြန်မာစာ စမ်းသပ်ခြင်း / Voucher Preview"
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        x_VrLabelFonts = cboFonts.Text
        x_VrLabelFontsStyle = cboFontStyle.Text
        x_VrLabelFontsSize = CSng(cboFontSize.Text)
        ConfigUpdate()
        MsgBox("Update Complete")
        Me.Close()
    End Sub
End Class