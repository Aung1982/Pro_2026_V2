Imports System.Data.SQLite

Public Class FrmSelectSalePerson
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboStaff.Text <> "" Then
            Dim chk_Stock As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & cboStaff.Text & "' LIMIT 1")
            If (chk_Stock = "") Then
                'CreateTBL_Off("INSERT INTO TblStaff (Staff) values ('" & cboStaff.Text & "');")
                FrmSalePerson.ShowDialog()
                load_()
            End If
        End If
        Selected_SalePerson = cboStaff.Text
        Me.Close()
    End Sub

    Private Sub FrmSelectSalePerson_Load(sender As Object, e As EventArgs) Handles Me.Load
        load_()
    End Sub
    Private Sub load_()
        Dim qry As String = "Select Staff From TblStaff"
        Dim dt As DataTable
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(qry, con_off)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        Dim R As DataRow = dt.NewRow
        R("Staff") = ""
        dt.Rows.InsertAt(R, 0)
        cboStaff.DataSource = dt
        cboStaff.DisplayMember = "Staff"
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub
End Class