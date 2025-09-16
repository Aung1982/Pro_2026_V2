Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmSelectSalePerson
    Dim img_Odr As Image = System.Drawing.Image.FromFile(Application.StartupPath & "\xData\xAppImg\enter_img.png")
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles PictureBox4.Click

        'CREATE TABLE TblStaff (AID INTEGER, Staff TEXT,PRIMARY KEY(AID AUTOINCREMENT))

        If cboStaff.Text <> "" Then
            If SrvCloud = "f" Then
                Dim chk_Stock As String = GetID_to_String("SELECT Top(1) Staff FROM TblStaff WHERE Staff = N'" & cboStaff.Text & "'")
                If (chk_Stock = "") Then
                    CreateTBL("INSERT INTO TblStaff (Staff) values (N'" & cboStaff.Text & "');")
                End If
            Else
                Dim chk_Stock As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & cboStaff.Text & "' LIMIT 1")
                If (chk_Stock = "") Then
                    CreateTBL_Off("INSERT INTO TblStaff (Staff) values ('" & cboStaff.Text & "');")
                End If
            End If
        End If

        Selected_SalePerson = cboStaff.Text
        Me.Close()
    End Sub

    Private Sub FrmSelectSalePerson_Load(sender As Object, e As EventArgs) Handles Me.Load
        PictureBox4.BackgroundImage = img_Odr
        Dim qry As String = "Select Staff From TblStaff"
        Dim dt As DataTable
        Dim ds As New DataSet
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter(qry, conn)
            da.Fill(ds, "E")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(qry, con_off)
            da.Fill(ds, "E")
        End If
        dt = ds.Tables("E")
        Dim R As DataRow = dt.NewRow
        R("Staff") = ""
        dt.Rows.InsertAt(R, 0)
        cboStaff.DataSource = dt
        cboStaff.DisplayMember = "Staff"

    End Sub
End Class