Imports System.Data.SqlClient

Public Class FrmOwnerPwd
    Public OwnerPwd As Boolean

    Private Sub FrmOwnerPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        OwnerPwd = False
        lblPhNo.Text = RegPhNo
        txtPwd.Text = ""
        txtPwd.Focus()
    End Sub
    Private Sub txtPwd_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPwd.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtPwd.Text <> "" Then
                    Dim dt As DataTable
                    dt = Api_DtTable("http://" & ApiUrl & "/api/Global/loadPermission/" & DbName & "/Admin/" & txtPwd.Text)
                    If dt.Rows.Count > 0 Then
                            OwnerPwd = True
                            Me.Close()
                        Else
                            MsgBox("Owner password is worng!")
                            OwnerPwd = False
                        End If
                    End If
        End Select
    End Sub
End Class