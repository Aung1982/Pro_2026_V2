Imports System.Data.SqlClient
Imports System.Data.SQLite
Public Class FrmCustomerInList
    Public isDeli As Boolean
    Private Sub LoadCustomer(ByVal v1 As String)

        Dim sq As String = "AID,CName,PhNo,Address,Town From TblCProfile "
        If isDeli Then sq = "AID,DName as CName,PhNo,Address,Town From TblDProfile "

        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        If SrvCloud = "f" Then
            Dim da As SqlDataAdapter
            da = New SqlDataAdapter("Select  " & sq & v1, conn)
            da.Fill(ds, "A")
        Else
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select  " & sq & v1, con_off)
            da.Fill(ds, "A")
        End If
        'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = .Item("CName").ToString
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("AID")
                    DGV_AllList.Rows(j).Cells(4).Value = .Item("Town").ToString
                    'DGV_AllList.Rows(j).Cells(5).Value = .Item("Division").ToString
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11
                End With
            Next
        End If
    End Sub

    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        Dim sq As String = "AID,CName,PhNo,Address,Town From TblCProfile "
        If isDeli Then sq = "AID,DName as CName,PhNo,Address,Town From TblDProfile "

        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "CName"
                If isDeli Then fit = "DName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "CName"
                        If isDeli Then fit = "DName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                    Case "မြို့"
                        fit = "Town"
                End Select
                Dim odr As String = " order by CName"
                If isDeli Then odr = " order by DName"
                If SrvCloud = "f" Then
                    LoadCustomer(" Where " & fit & " like '%" & txtSCName.Text & "%'" & odr)
                Else
                    LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%') " & odr)
                End If
            Else
                LoadCustomer("")
            End If
        End If
    End Sub
    'TblCProfile (CName,PhNo,Address,OAmt,rKey,Remark,limitAmt)
    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            Dim cAID As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
            If cAID <> "" Then
                FrmCustomerIn.CName = txtSCName.Text
                FrmCustomerIn.CAID = cAID

                FrmCustomerOut.CName = txtSCName.Text
                FrmCustomerOut.CAID = cAID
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
                    Dim cAID As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                    If cAID <> "" Then
                        FrmCustomerIn.CName = txtSCName.Text
                        FrmCustomerIn.CAID = cAID

                        FrmCustomerOut.CName = txtSCName.Text
                        FrmCustomerOut.CAID = cAID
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
                'TblDProfile   AID,DName, PhNo, Address, OAmt, Town, rKey
                Dim cAID As String = ""
                If SrvCloud = "f" Then
                    Dim sq As String = "Select Top(1) AID From TblCProfile Where CName = N'" & txtSCName.Text & "'"
                    If isDeli Then sq = "Select Top(1) AID From TblDProfile Where DName = N'" & txtSCName.Text & "'"
                    cAID = GetID_to_String(sq)
                Else
                    Dim sq As String = "Select Top(1) AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1"
                    If isDeli Then sq = "Select Top(1) AID From TblDProfile Where DName = '" & txtSCName.Text & "' LIMIT 1"
                    cAID = GetID_to_String_off(sq)
                End If

                If cAID <> "" Then
                    FrmCustomerIn.CName = txtSCName.Text
                    FrmCustomerIn.CAID = cAID

                    FrmCustomerOut.CName = txtSCName.Text
                    FrmCustomerOut.CAID = cAID
                    Me.Close()
                End If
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