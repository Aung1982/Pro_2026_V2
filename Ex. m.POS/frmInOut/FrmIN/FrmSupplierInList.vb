Imports System.Data.SqlClient
Imports System.Data.SQLite

Public Class FrmSupplierInList
    Private Sub LoadCustomer(ByVal v1 As String)
        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select  AID,SName,PhNo,Address,Town,isConsign,Division From TblSProfile " & v1, conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address,Town,isConsign,Division From TblSProfile " & v1, con_off)
            da.Fill(ds, "A")
        End If
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = .Item("SName").ToString
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("AID")
                    DGV_AllList.Rows(j).Cells(4).Value = .Item("Town").ToString
                    DGV_AllList.Rows(j).Cells(7).Value = .Item("Division").ToString
                    If .Item("isConsign") = 0 Then
                        DGV_AllList.Rows(j).Cells(5).Value = False
                    Else
                        DGV_AllList.Rows(j).Cells(5).Value = True
                    End If
                    DGV_AllList.Rows(j).Cells(6).Value = .Item("isConsign")
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11

                End With
            Next
        End If
    End Sub
    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "SName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "SName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                    Case "မြို့"
                        fit = "Town"
                End Select
                If SrvCloud = "f" Then
                    LoadCustomer(" Where " & fit & " like '%" & txtSCName.Text & "%'  order by SName")
                Else
                    LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%')  order by SName")
                End If
            Else
                LoadCustomer("")
            End If
        End If
    End Sub
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            Dim cAID As Integer = DGV_AllList.CurrentRow.Cells(3).Value
            If cAID > 0 Then
                FrmSupplierIn.CName = txtSCName.Text
                FrmSupplierIn.SAID = cAID

                FrmSupplierOut.CName = txtSCName.Text
                FrmSupplierOut.SAID = cAID

                FrmSupplierOutPaidConsign.CName = txtSCName.Text
                FrmSupplierOutPaidConsign.SAID = cAID

                Me.Close()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataGridView2_KeyDown(sender As Object, e As KeyEventArgs) Handles DGV_AllList.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
                    txtSCName.Focus()
                    Dim cAID As Integer = DGV_AllList.CurrentRow.Cells(3).Value
                    If cAID > 0 Then
                        FrmSupplierIn.CName = txtSCName.Text
                        FrmSupplierIn.SAID = cAID

                        FrmSupplierOut.CName = txtSCName.Text
                        FrmSupplierOut.SAID = cAID

                        FrmSupplierOutPaidConsign.CName = txtSCName.Text
                        FrmSupplierOutPaidConsign.SAID = cAID
                        Me.Close()
                    End If
                Catch ex As Exception
                End Try
            Case Keys.Up
                If DGV_AllList.RowCount > 0 And DGV_AllList.CurrentRow.Index = 0 Then
                    txtSCName.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSCName.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If DGV_AllList.RowCount > 0 Then
                    DGV_AllList.Focus()
                    DGV_AllList.Rows(0).Selected = True
                End If
            Case Keys.Enter
                Dim cAID() As Integer
                If SrvCloud = "f" Then
                    cAID = GetString_to_ID_2Val("Select Top(1) AID,isConsign From TblSProfile Where SName = N'" &
                                           txtSCName.Text & "'")
                Else
                    cAID = GetString_to_ID_off2Val("Select AID,isConsign From TblSProfile Where SName = '" &
                                               txtSCName.Text & "' LIMIT 1")
                End If
                FrmSupplierIn.CName = txtSCName.Text
                FrmSupplierIn.SAID = cAID(0)

                FrmSupplierOut.CName = txtSCName.Text
                FrmSupplierOut.SAID = cAID(0)

                FrmSupplierOutPaidConsign.CName = txtSCName.Text
                FrmSupplierOutPaidConsign.SAID = cAID(0)
                Me.Close()
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCustomer("")
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

End Class