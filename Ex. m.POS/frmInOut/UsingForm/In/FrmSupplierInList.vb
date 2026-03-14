Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.IO
Imports System.Net
Imports Newtonsoft.Json.Linq

Public Class FrmSupplierInList
    Public filter As String
    Private Sub LoadCustomer(ByVal v1 As String)

        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select  AID,SName,PhNo,Address,Town,isConsign,Division From TblSProfile " & v1, con_off)
        da.Fill(ds, "A")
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
                Dim x As String = ""
                If filter <> "" Then x = " and isConsign = '" & filter & "'"
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%') " & x & " order by SName")
            Else
                Dim x As String = ""
                If filter <> "" Then x = " Where isConsign = '" & filter & "'"
                LoadCustomer(x)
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

                FrmSupplierPaidByVouOnly.CName = txtSCName.Text
                FrmSupplierPaidByVouOnly.SAID = cAID

                FrmSupplierOut.CName = txtSCName.Text
                FrmSupplierOut.SAID = cAID
                FrmSupplierOut.CPh = DGV_AllList.CurrentRow.Cells(1).Value
                FrmSupplierOut.CAddress = DGV_AllList.CurrentRow.Cells(2).Value

                FrmSupplierOutPaidConsign.CName = txtSCName.Text
                FrmSupplierOutPaidConsign.SAID = cAID

                FrmConsignPaid.CName = txtSCName.Text
                FrmConsignPaid.SAID = cAID

                UC_P2.CustName = txtSCName.Text
                UC_P2.CustID = cAID
                UC_P2.ConsigID = DGV_AllList.CurrentRow.Cells(6).Value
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

                        FrmSupplierPaidByVouOnly.CName = txtSCName.Text
                        FrmSupplierPaidByVouOnly.SAID = cAID

                        FrmSupplierOutPaidConsign.CName = txtSCName.Text
                        FrmSupplierOutPaidConsign.SAID = cAID

                        FrmConsignPaid.CName = txtSCName.Text
                        FrmConsignPaid.SAID = cAID

                        UC_P2.CustName = txtSCName.Text
                        UC_P2.CustID = cAID
                        UC_P2.ConsigID = DGV_AllList.CurrentRow.Cells(6).Value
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
                Dim cAID() As Integer = GetString_to_ID_off2Val("Select AID,isConsign From TblSProfile Where SName = '" &
                                               txtSCName.Text & "' LIMIT 1")

                FrmSupplierIn.CName = txtSCName.Text
                FrmSupplierIn.SAID = cAID(0)

                FrmSupplierOut.CName = txtSCName.Text
                FrmSupplierOut.SAID = cAID(0)

                FrmSupplierPaidByVouOnly.CName = txtSCName.Text
                FrmSupplierPaidByVouOnly.SAID = cAID(0)

                FrmSupplierOutPaidConsign.CName = txtSCName.Text
                FrmSupplierOutPaidConsign.SAID = cAID(0)

                FrmConsignPaid.CName = txtSCName.Text
                FrmConsignPaid.SAID = cAID(0)

                UC_P2.CustName = txtSCName.Text
                UC_P2.CustID = cAID(0)
                UC_P2.ConsigID = cAID(1)
                Me.Close()
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim x As String = ""
        If filter <> "" Then x = " Where isConsign = '" & filter & "'"
        LoadCustomer(x)
        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
        LoadTextFiles()
        If is_Consigment Then
            DGV_AllList.Columns(5).Visible = True
        Else
            DGV_AllList.Columns(5).Visible = False
        End If
        DesignDGV(DGV_AllList)
    End Sub

    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            frmSupplierSub.cboDivision.Items.Clear()
            frmSupplierSub.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With frmSupplierSub
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Purchase/Edit_Profile_Supplier_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    frmSupplierSub.ChkConsig.Enabled = False
                    CName_ = dt.Rows(0).Item("SName").ToString
                    .txtName.Text = dt.Rows(0).Item("SName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("SName").ToString
                    .cboTown.Text = dt.Rows(0).Item("Town").ToString
                    .cboDivision.Text = dt.Rows(0).Item("Division").ToString
                    If dt.Rows(0).Item("isConsign") = 0 Then
                        frmSupplierSub.ChkConsig.Checked = False
                    Else
                        frmSupplierSub.ChkConsig.Checked = True
                    End If
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                    .ShowDialog()
                    Dim x As String = ""
                    If filter <> "" Then x = " Where isConsign = '" & filter & "'"
                    LoadCustomer(x)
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
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Del_Profile_Supplier", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';")
                        SendNoti("", "Delete from TblSProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "'«")
                        DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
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
        frmSupplierSub.ShowDialog()
        Dim cAID As String = GetID_to_String_off("Select SName From TblSProfile Order by AID DESC LIMIT 1")
        txtSCName.Text = cAID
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
End Class