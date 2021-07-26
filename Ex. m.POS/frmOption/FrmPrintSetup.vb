
Imports System.Xml
    Imports System.IO
Public Class FrmPrintSetup

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If CboPaperSize.Text = "" Then
            MsgBox("Select Paper Size!")
            Exit Sub
        End If
        Dim XmlName As String = "PageSetup"
        Dim fileLoc As String = Application.StartupPath & "\" & XmlName & ".xml"
        'If File.Exists(fileLoc) = False Then
        If File.Exists(fileLoc) = True Then
            Dim Dl As New XmlDocument()
            Dl.Load(fileLoc)
            Dl.RemoveAll()
        End If

        Dim Settings As New XmlWriterSettings()
        Dim XmlWrt As XmlWriter = XmlWriter.Create(fileLoc, Settings)
        With XmlWrt
            .WriteStartDocument()
            .WriteComment("Page Setup Data.")
            .WriteStartElement("Data")
            .WriteStartElement("PrtData")

            .WriteStartElement("PaperKind")
            .WriteString(CboPaperSize.Text)
            .WriteEndElement()

            .WriteStartElement("Landscape")
            If RadLansc.Checked = True Then
                .WriteString("1")
            Else
                .WriteString("0")
            End If
            .WriteEndElement()

            .WriteStartElement("Left")
            .WriteString(ChangeNumber(txtLeft.Text))
            .WriteEndElement()

            .WriteStartElement("Right")
            .WriteString(ChangeNumber(txtRight.Text))
            .WriteEndElement()

            .WriteStartElement("Top")
            .WriteString(ChangeNumber(txtTop.Text))
            .WriteEndElement()

            .WriteStartElement("Bottom")
            .WriteString(ChangeNumber(txtBotton.Text))
            .WriteEndElement()
            .WriteEndElement()
            .WriteEndDocument()
            .Close()
        End With
        Select Case CboPaperSize.Text
            Case "A3"
                Paper_Kind = Printing.PaperKind.A3
            Case "A4"
                Paper_Kind = Printing.PaperKind.A4
            Case "A5"
                Paper_Kind = Printing.PaperKind.A5
            Case "B4(JIS)"
                Paper_Kind = Printing.PaperKind.B4JisRotated
            Case "B5(JIS)"
                Paper_Kind = Printing.PaperKind.B5JisRotated
            Case "Legal"
                Paper_Kind = Printing.PaperKind.Legal
            Case "Letter"
                Paper_Kind = Printing.PaperKind.Letter
            Case "Statement"
                Paper_Kind = Printing.PaperKind.Statement
            Case "Tabloid"
                Paper_Kind = Printing.PaperKind.Tabloid
            Case Else
                Paper_Kind = Printing.PaperKind.A4
        End Select
        '  If RadPortrait.Checked = True Then
        Paper_Lansc = RadLansc.Checked
        '   Else
        ' Paper_Lansc = True
        '   End If
        Paper_Left = ChangeNumber(txtLeft.Text) * 100
        Paper_Right = ChangeNumber(txtRight.Text) * 100
        Paper_Top = ChangeNumber(txtTop.Text) * 100
        Paper_Bottom = ChangeNumber(txtBotton.Text) * 100

        MsgBox("Saved Setting!")
        Me.Close()
    End Sub

    'Private Sub UCPrintSetup_Load(sender As Object, e As EventArgs) Handles Me.Load
    Public Sub LoadIni()
        Select Case Paper_Kind
            Case Printing.PaperKind.A3
                CboPaperSize.Text = "A3"
            Case Printing.PaperKind.A4
                CboPaperSize.Text = "A4"
            Case Printing.PaperKind.A5
                CboPaperSize.Text = "A5"
            Case Printing.PaperKind.B4JisRotated
                CboPaperSize.Text = "B4 (JIS)"
            Case Printing.PaperKind.B5JisRotated
                CboPaperSize.Text = "B5 (JIS)"
            Case Printing.PaperKind.Legal
                CboPaperSize.Text = "Legal"
            Case Printing.PaperKind.Letter
                CboPaperSize.Text = "Letter"
            Case Printing.PaperKind.Statement
                CboPaperSize.Text = "Statement"
            Case Printing.PaperKind.Tabloid
                CboPaperSize.Text = "Tabloid"
            Case Else
                CboPaperSize.Text = "A4"
        End Select
        txtLeft.Text = CStr(Paper_Left / 100)
        txtRight.Text = CStr(Paper_Right / 100)
        txtTop.Text = CStr(Paper_Top / 100)
        txtBotton.Text = CStr(Paper_Bottom / 100)
        '   If Paper_Lansc = True Then
        RadLansc.Checked = Paper_Lansc
    End Sub
End Class
