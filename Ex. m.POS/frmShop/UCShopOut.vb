Imports System.IO

Public Class UCShopOut
    Public Shared U As UCShopOut
    Private Sub UCShopOut_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim Path_ As String = Application.StartupPath & "\InfoBanner" & "\" & Banner_Img
        If File.Exists(Path_) Then
            Dim imgInfo As Image = System.Drawing.Image.FromFile(Path_)
            picInfo.Image = imgInfo
        End If
    End Sub

    Public Sub Ini()
        FrmDeshboard.Option_Select = "Report"
        FrmDeshboard.btnOption.Visible = False
        lblInfo.Visible = True
        lblInfo.Text = Ho_Information
    End Sub

    Private Sub UCShopOut_Leave(sender As Object, e As EventArgs) Handles Me.Leave

    End Sub

    Private Sub picInfo_Click(sender As Object, e As EventArgs) Handles picInfo.Click
        If Banner_Link <> "" Then NavigateWebURL(Banner_Link, l_Browser)
    End Sub
End Class
