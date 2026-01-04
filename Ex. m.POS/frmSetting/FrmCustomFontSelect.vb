Imports System.Drawing.Text
Imports System.IO

Public Class FrmCustomFontSelect
    Private pfc As New PrivateFontCollection
    Private FontMap As New Dictionary(Of String, FontFamily)

    Private Sub LoadFontsToComboBox()

        Dim fontDir As String = Application.StartupPath & "\VouFonts"
        If Not Directory.Exists(fontDir) Then Exit Sub
        cboFonts.Items.Clear()
        FontMap.Clear()

        ' ❌ pfc = New PrivateFontCollection()  ← ဒီလို မလုပ်တော့

        For Each f As String In Directory.GetFiles(fontDir, "*.ttf")
            Try
                pfc.AddFontFile(f)
                Dim fam As FontFamily = pfc.Families(pfc.Families.Length - 1)

                cboFonts.Items.Add(fam.Name)
                FontMap(fam.Name) = fam

            Catch ex As Exception
            End Try
        Next

    End Sub

    Private Sub cboFonts_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFonts.SelectedIndexChanged
        Dim fname As String = cboFonts.SelectedItem.ToString()
        If FontMap.ContainsKey(fname) Then
            Dim f As New Font(FontMap(fname), 10, FontStyle.Regular)
            cboFonts.Font = f
            lblFonts.Font = f
        End If
    End Sub
    Private Sub cboFonts_DrawItem(sender As Object, e As DrawItemEventArgs) Handles cboFonts.DrawItem
        If e.Index < 0 Then Exit Sub
        Dim fname As String = cboFonts.Items(e.Index).ToString()
        Dim f As Font
        If FontMap.ContainsKey(fname) Then
            f = New Font(FontMap(fname), 9)
        Else
            f = Me.Font
        End If
        e.DrawBackground()
        e.Graphics.DrawString(fname, f, Brushes.Black, e.Bounds)
        e.DrawFocusRectangle()
    End Sub

    Private Sub FrmCustomFontSelect_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadFontsToComboBox()
    End Sub
End Class