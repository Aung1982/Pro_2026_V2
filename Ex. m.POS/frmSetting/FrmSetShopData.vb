Imports System.Drawing.Text
Imports System.IO
Imports System.Windows.Forms.VisualStyles.VisualStyleElement




Public Class FrmSetShopData



    Private Sub FrmSetShopData_Load(sender As Object, e As EventArgs) Handles Me.Load
        'ChkVrInPoint.Checked = x_VrInPoint

        txtVShop.Text = x_SName
        txtSType.Text = x_SType
        txtVAddress.Text = x_SAddress
        txtVPhNo.Text = x_SPhNo
        'txtVmail.Text = x_SeMail
        'txtVSRmk.Text = x_SRemark
        'ChkVrInChange.Checked = x_VrInChange
    End Sub
    Private Sub UpdShop()
        x_SName = txtVShop.Text
        x_SType = txtSType.Text
        x_SAddress = txtVAddress.Text
        x_SPhNo = txtVPhNo.Text
        'x_SRemark = txtVSRmk.Text
        'x_VrInChange = ChkVrInChange.Checked
        'x_VrInPoint = ChkVrInPoint.Checked
        'x_VrIn3inRemark = ChkVrInRemark.Checked
        If ConfigUpdate() Then
            MsgBox("Complete!")
            Exit Sub
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        UpdShop()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class