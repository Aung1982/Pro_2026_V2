Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmChangeStaffGetName

    Private Sub FrmChangeStaffGetName_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim qry As String = "Select Staff From TblStaff"
        Dim dt As DataTable
        Dim ds As New DataSet
        If SrvCloud = "c" Then
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
        Else
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(qry, conn)
            da.Fill(ds, "E")
        End If

        dt = ds.Tables("E")

        Dim R As DataRow = dt.NewRow
        R("Staff") = ""
        dt.Rows.InsertAt(R, 0)

        cboBankName.DataSource = dt
        cboBankName.DisplayMember = "Staff"
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If cboBankName.Text <> "" Then
            Me.Close()
        Else
            MsgBox("Select Staff Name!")
        End If
    End Sub
End Class