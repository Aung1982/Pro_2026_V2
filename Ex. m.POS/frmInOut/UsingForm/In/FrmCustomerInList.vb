Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports Newtonsoft.Json.Linq
Public Class FrmCustomerInList
    Public isDeli As Boolean
    Private Sub LoadCustomer(ByVal v1 As String)
        Dim sq As String = "AID,CName,PhNo,Address,Town From TblCProfile "
        If isDeli Then sq = "AID,DName as CName,PhNo,Address,Town From TblDProfile "

        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  " & sq & v1, con_off)
        da.Fill(ds, "A")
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
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%') " & odr)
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
                FrmCustomerIn.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                FrmCustomerIn.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString

                FrmCustomerInPaidByVouOnly.CName = txtSCName.Text
                FrmCustomerInPaidByVouOnly.CAID = cAID

                FrmCustomerOut.CName = txtSCName.Text
                FrmCustomerOut.CAID = cAID

                FrmAddServiceItem.CName = txtSCName.Text
                FrmAddServiceItem.CAID = cAID
                FrmAddServiceItem.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                FrmAddServiceItem.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString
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
                        FrmCustomerIn.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                        FrmCustomerIn.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString

                        FrmCustomerInPaidByVouOnly.CName = txtSCName.Text
                        FrmCustomerInPaidByVouOnly.CAID = cAID

                        FrmCustomerOut.CName = txtSCName.Text
                        FrmCustomerOut.CAID = cAID

                        FrmAddServiceItem.CName = txtSCName.Text
                        FrmAddServiceItem.CAID = cAID
                        FrmAddServiceItem.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                        FrmAddServiceItem.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString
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
                Dim sq As String = "Select   AID From TblCProfile Where CName = '" & txtSCName.Text & "' LIMIT 1"
                If isDeli Then sq = "Select   AID From TblDProfile Where DName = '" & txtSCName.Text & "' LIMIT 1"
                Dim cAID As String = GetID_to_String_off(sq)
                If cAID <> "" Then
                    FrmCustomerIn.CName = txtSCName.Text
                    FrmCustomerIn.CAID = cAID
                    FrmCustomerIn.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                    FrmCustomerIn.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString

                    FrmCustomerInPaidByVouOnly.CName = txtSCName.Text
                    FrmCustomerInPaidByVouOnly.CAID = cAID

                    FrmCustomerOut.CName = txtSCName.Text
                    FrmCustomerOut.CAID = cAID

                    FrmAddServiceItem.CName = txtSCName.Text
                    FrmAddServiceItem.CAID = cAID
                    FrmAddServiceItem.CPh = DGV_AllList.CurrentRow.Cells(1).Value.ToString
                    FrmAddServiceItem.CAddress = DGV_AllList.CurrentRow.Cells(2).Value.ToString
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadTextFiles()
        LoadCustomer("")

        If isDeli Then
            Button1.Visible = False
        Else
            Button1.Visible = True
        End If
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
        DesignDGV(DGV_AllList)
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .RowTemplate.Height = 38
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(125, 125, 125)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White 'Color.FromArgb(247, 247, 247) '  Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.White ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
        End With
    End Sub

    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmAddCustomer.cboDivision.Items.Clear()
            FrmAddCustomer.cboDivision.Items.AddRange(lines)
        End If
    End Sub

    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmAddCustomer
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Sale/Edit_Profile_Customer_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    CName_ = dt.Rows(0).Item("CName").ToString
                    .txtName.Text = dt.Rows(0).Item("CName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                    .cboTown.Text = dt.Rows(0).Item("Town").ToString
                    .cboDivision.Text = dt.Rows(0).Item("Division").ToString

                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                    '.txt.Text = ds.Tables("E").Rows(0).Item("limitAmt")

                    .ShowDialog()
                    LoadCustomer("") '" Where UPPER(CName) like UPPER('%" & CName_ & "%')  order by CName")
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub Del_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then

                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';")
                        SendNoti("", "Delete from TblCProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "'«")
                    End If
                    LoadCustomer("")
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub Dgv_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) 'Handles DataGridView1.MouseClick
        Try
            If DGV_AllList.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGV_AllList.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGV_AllList.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGV_AllList.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip1.Location = New Point(e.X, e.Y + 90)
                        MenuStrip1.Show()
                    End If
                End If
            End If
            '     End If
        Catch ex As Exception
            'MsgBox("Invalid Edit!")
        End Try
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button1.Click
        With FrmAddCustomer

            .ShowDialog()
        End With
        Dim cAID As String = GetID_to_String_off("Select CName From TblCProfile Order by AID DESC LIMIT 1")
        txtSCName.Text = cAID
    End Sub
End Class