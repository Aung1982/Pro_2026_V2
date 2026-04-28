Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSelectSalePerson
    Private Sub PictureBox4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Intr_Condi = True Then
            DoStaff()
        Else
            If cboStaff.Text <> "" Then
                Dim chk_Stock As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & cboStaff.Text & "' LIMIT 1")
                If (chk_Stock = "") Then
                    'FrmSalePerson.ShowDialog()
                    'load_()
                    MsgBox("Select again!")
                Else
                    Selected_SalePerson = cboStaff.Text
                End If
            End If
        End If
        Me.Close()
    End Sub

    Private Sub DoStaff()

        Try
            cboStaff.Text = UnUsedRemove(cboStaff.Text)
            If cboStaff.Text <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("txtName") = cboStaff.Text
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("RegAcNo") = RegAcNo
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Me.Cursor = Cursors.WaitCursor
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/SalePerson_Check", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        Dim chk_Stock As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & cboStaff.Text & "' LIMIT 1")
                        If (chk_Stock = "") Then
                            CreateTBL_Off("INSERT INTO TblStaff (Staff) values ('" + cboStaff.Text + "')")
                        End If
                        Selected_SalePerson = cboStaff.Text
                    Else
                        MsgBox(responseDictnew("message").ToString)
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmSelectSalePerson_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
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