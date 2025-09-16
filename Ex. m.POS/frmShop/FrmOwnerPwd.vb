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
                    If SrvCloud = "f" Then
                        Dim qry As String = "Select  AID,UserName,Pwd,ExpDate,LoginType,Mac,LogInStd_79,rKey From TblAccount As S Where UserName = N'Admin' and Pwd = N'" + txtPwd.Text + "'"
                        Dim ds As New DataSet
                        Dim da As SqlDataAdapter
                        da = New SqlDataAdapter(qry, conn)
                        da.Fill(ds, "E")
                        dt = ds.Tables("E")
                    Else
                        Dim url_ As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getLogin_79/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/" & RegPhNo & "/" & txtPwd.Text
                        dt = Api_DtTable(url_)
                    End If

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