Imports System.Data.SQLite

Public Class FrmSetCustomerNameInOrder
    Public C_AID As Integer
    Private Sub FrmSetCustomerNameInOrder_Load(sender As Object, e As EventArgs) Handles Me.Load
        C_AID = ""
    End Sub
    Private Sub cData_Offline()
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblCProfile Where CName = '" & txtSCName.Text & "'", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                C_AID = dt.Rows(0).Item("AID")
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        cData_Offline()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If C_AID = 0 Then
            MsgBox("Select customer!")
        Else
            Me.Close()
        End If
    End Sub
End Class