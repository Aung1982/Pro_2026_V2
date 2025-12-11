
Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
'FrmOtherUserList.isFixed
Public Class FrmOtherUserList
    Public isFixed As Integer
    Private Sub LoadCustomer(ByVal v1 As String)
        DGV_AllList.Rows.Clear()
        Dim dt As DataTable
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address From TblOProfile " & v1, con_off)
            da.Fill(ds, "A")
        dt = ds.Tables("A")
        If ds.Tables("A").Rows().Count > 0 Then
            For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                DGV_AllList.Rows.Add()
                With ds.Tables("A").Rows(j)
                    DGV_AllList.Rows(j).Cells(0).Value = .Item("CName").ToString
                    DGV_AllList.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                    DGV_AllList.Rows(j).Cells(2).Value = .Item("Address").ToString
                    DGV_AllList.Rows(j).Cells(3).Value = .Item("AID")
                    DGV_AllList.Rows(j).Height = 30
                    DGV_AllList.Rows(j).DefaultCellStyle.Font = Ft11
                End With
            Next
        End If
    End Sub

    Private Sub txtSCName_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtSCName.TextChanged
        If cboSearchType.Text <> "" Then
            If txtSCName.Text <> "" Then
                Dim fit As String = "CName"
                Select Case cboSearchType.Text
                    Case "အမည်"
                        fit = "CName"
                    Case "ဖုန်းနံပါတ်"
                        fit = "PhNo"
                End Select
                LoadCustomer(" Where UPPER(" & fit & ") like UPPER('%" & txtSCName.Text & "%')  and isFixed = '" & isFixed & "' order by CName")
            Else
                LoadCustomer(" Where  isFixed = '" & isFixed & "' order by CName")
            End If
        End If
    End Sub

    Private Sub DataGridView2_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DGV_AllList.CellDoubleClick
        Try
            txtSCName.Text = DGV_AllList.CurrentRow.Cells(0).Value
            txtSCName.Focus()
            Dim cAID As String = DGV_AllList.CurrentRow.Cells(3).Value.ToString
            If cAID <> "" Then
                frmOtherIn.OName = txtSCName.Text
                frmOtherIn.OAID = cAID

                FrmSaYanForFixedAst.OName = txtSCName.Text
                FrmSaYanForFixedAst.OAID = cAID

                FrmFixedAssets.OName = txtSCName.Text
                FrmFixedAssets.OAID = cAID

                FrmOtherOut.OName = txtSCName.Text
                FrmOtherOut.OAID = cAID

                FrmFixedOpening.OName = txtSCName.Text
                FrmFixedOpening.OAID = cAID

                FrmBankHire.OName = txtSCName.Text
                FrmBankHire.OAID = cAID

                FrmBankHireOpening.OName = txtSCName.Text
                FrmBankHireOpening.OAID = cAID

                frmPrepaidExpenses.OName = txtSCName.Text
                frmPrepaidExpenses.OAID = cAID

                frmPrepaidExpensesOpening.OName = txtSCName.Text
                frmPrepaidExpensesOpening.OAID = cAID

                FrmPrepaidReceived.OName = txtSCName.Text
                FrmPrepaidReceived.OAID = cAID

                FrmPrepaidReceivedOpening.OName = txtSCName.Text
                FrmPrepaidReceivedOpening.OAID = cAID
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
                        frmOtherIn.OName = txtSCName.Text
                        frmOtherIn.OAID = cAID

                        FrmSaYanForFixedAst.OName = txtSCName.Text
                        FrmSaYanForFixedAst.OAID = cAID

                        FrmFixedAssets.OName = txtSCName.Text
                        FrmFixedAssets.OAID = cAID

                        FrmOtherOut.OName = txtSCName.Text
                        FrmOtherOut.OAID = cAID

                        FrmFixedOpening.OName = txtSCName.Text
                        FrmFixedOpening.OAID = cAID

                        FrmBankHire.OName = txtSCName.Text
                        FrmBankHire.OAID = cAID

                        FrmBankHireOpening.OName = txtSCName.Text
                        FrmBankHireOpening.OAID = cAID

                        frmPrepaidExpenses.OName = txtSCName.Text
                        frmPrepaidExpenses.OAID = cAID

                        frmPrepaidExpensesOpening.OName = txtSCName.Text
                        frmPrepaidExpensesOpening.OAID = cAID

                        FrmPrepaidReceived.OName = txtSCName.Text
                        FrmPrepaidReceived.OAID = cAID

                        FrmPrepaidReceivedOpening.OName = txtSCName.Text
                        FrmPrepaidReceivedOpening.OAID = cAID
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
                Dim cAID As String = GetID_to_String_off("Select AID From TblOProfile Where CName = '" & txtSCName.Text & "' and isFixed = '" & isFixed & "' LIMIT 1")
                If cAID <> "" Then
                    frmOtherIn.OName = txtSCName.Text
                    frmOtherIn.OAID = cAID

                    FrmSaYanForFixedAst.OName = txtSCName.Text
                    FrmSaYanForFixedAst.OAID = cAID

                    FrmFixedAssets.OName = txtSCName.Text
                    FrmFixedAssets.OAID = cAID

                    FrmOtherOut.OName = txtSCName.Text
                    FrmOtherOut.OAID = cAID

                    FrmFixedOpening.OName = txtSCName.Text
                    FrmFixedOpening.OAID = cAID

                    FrmBankHire.OName = txtSCName.Text
                    FrmBankHire.OAID = cAID

                    FrmBankHireOpening.OName = txtSCName.Text
                    FrmBankHireOpening.OAID = cAID

                    frmPrepaidExpenses.OName = txtSCName.Text
                    frmPrepaidExpenses.OAID = cAID

                    frmPrepaidExpensesOpening.OName = txtSCName.Text
                    frmPrepaidExpensesOpening.OAID = cAID

                    FrmPrepaidReceived.OName = txtSCName.Text
                    FrmPrepaidReceived.OAID = cAID

                    FrmPrepaidReceivedOpening.OName = txtSCName.Text
                    FrmPrepaidReceivedOpening.OAID = cAID
                    Me.Close()
                End If
        End Select
    End Sub
    Private Sub FrmAddCustomerList_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCustomer(" Where  isFixed = '" & isFixed & "' order by CName")

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf Edit_Profile))
        MenuStrip1.Items.Add("Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf Del_Profile))
        MenuStrip1.Hide()

        AddHandler DGV_AllList.MouseClick, AddressOf Dgv_MouseClick
        txtSCName.Text = ""
        cboSearchType.SelectedIndex = 0
    End Sub

    Private Sub Edit_Profile()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOtherUserAdd
                Dim CName_ As String = ""
                'Dim ds As New DataSet
                'Dim da As SqlDataAdapter
                'da = New SqlDataAdapter("Select Top(1) AID,CName,PhNo,Address From TblOProfile As S Where CName = N'" &
                '                        DGV_AllList.CurrentRow.Cells(0).Value & "' and isFixed = '" & isFixed & "'", conn)
                'da.Fill(ds, "E")

                'Dim dt As DataTable
                'dt = Api_DtTable("http://" & ApiUrl & "/api/UCOthOut/Edit_Profile/" & DbName & "/" & DGV_AllList.CurrentRow.Cells(0).Value.ToString.Replace("/", "^") & "/" & isFixed)

                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("CName") = DGV_AllList.CurrentRow.Cells(0).Value.ToString
                jsonObject("isFixed") = isFixed.ToString

                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("UCOthOut/Edit_Profile_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If

                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .txtName.Enabled = False
                    CName_ = dt.Rows(0).Item("CName").ToString
                    .txtName.Text = dt.Rows(0).Item("CName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("CName").ToString

                    Dim OpnAmt As Double = ChangeNumber(dt.Rows(0).Item("OpnAmt").ToString)
                    If OpnAmt > 0 Then
                        .txtYaAmt.Text = 0
                        .txtPayAmt.Text = Tp(OpnAmt)
                    Else
                        .txtYaAmt.Text = Tp((-1) * OpnAmt)
                        .txtPayAmt.Text = 0
                    End If
                    '********
                    ',PayAmt,YaAmt
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .ShowDialog()
                    LoadCustomer(" Where  isFixed = '" & isFixed & "' order by CName")
                    .txtName.Enabled = True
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
            Dim d2 As Integer = MessageBox.Show("You want to other customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = DGV_AllList.CurrentRow.Cells(3).Value.ToString
                jsonObjectnew("RegKey") = RegKey

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_otherUser", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblOProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';")
                        SendNoti("", "Delete from TblOProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "'«")
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    '    Dim Q As String = "(Select Sum((InAmt  + InAmt_b) - (OutAmt + OutAmt_b)) from TblBalance As D1 where D1.OAID = S.AID and rKey = '" + RegKey + "' Group By D1.OAID) As Balance"
    '    Dim qry As String = "Select " + Q + " from TblOProfile As S Where rKey = '" & RegKey & "' and AID = N'" & DGV_AllList.CurrentRow.Cells(3).Value & "'"
    '    Dim Amt As Double = GetString_to_Double(qry)
    '    If Amt = 0 Then
    '        If CreateTBL("Delete from TblOProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';") Then
    '            DGV_AllList.Rows.Remove(DGV_AllList.CurrentRow)
    '            CreateTBL_Off("Delete from TblOProfile Where AID = '" & DGV_AllList.CurrentRow.Cells(3).Value & "';")
    '            MsgBox("Complete!")
    '        End If
    '    Else
    '        MsgBox("ငွေလက်ကျန် (" & Amt & ") ရှိနေသဖြင့် ဖျက်မရပါ!")
    '    End If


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
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        FrmOtherUserAdd.txtClrs()
        FrmOtherUserAdd.ShowDialog()
        Dim cAID As String = GetID_to_String_off("Select CName From TblOProfile Where isFixed = '" & isFixed & "' Order by AID DESC LIMIT 1")
        txtSCName.Text = cAID
    End Sub
End Class