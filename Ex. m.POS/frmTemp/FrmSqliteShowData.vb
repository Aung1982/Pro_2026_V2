Imports System.Data.SQLite
Public Class FrmSqliteShowData
    Private Sub FrmSqliteShowData_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadData()
    End Sub
    Private Sub LoadData()
        Dim da As SQLiteDataAdapter
        Dim ds As New DataSet

        da = New SQLiteDataAdapter("Select * From TblStock", con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows().Count > 0 Then

        End If
        DataGridView1.DataSource = Nothing
        'DataGridView1.AutoGenerateColumns = False
        DataGridView1.DataSource = ds.Tables("E")
    End Sub
End Class