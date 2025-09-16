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
    Private Sub btnChatWeb_Click(sender As Object, e As EventArgs)



    End Sub

    Public Sub Ini()

        If SrvCloud = "f" Then
            lblInfo.Visible = False
        Else
            lblInfo.Visible = True
        End If
        lblInfo.Text = Ho_Information
    End Sub

    Private Sub UCShopOut_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        'visi_(False)
    End Sub

    Private Sub picInfo_Click(sender As Object, e As EventArgs) Handles picInfo.Click
        If Banner_Link <> "" Then NavigateWebURL(Banner_Link, l_Browser)
    End Sub
End Class
