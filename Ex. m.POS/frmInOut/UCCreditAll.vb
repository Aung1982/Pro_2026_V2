Imports System.Data.SQLite
Imports System.IO
Imports System.Runtime.CompilerServices
Imports System.Threading
Imports Newtonsoft.Json.Linq

Public Class UCCreditAll
    Public Shared U As UCCreditAll
    Public Shared Dgv_Sup As DataGridView
    Public Shared Dgv_ByOne As DataGridView
    Public Shared DGV_Cust As DataGridView
    Public Shared DGV_Oth As DataGridView
    Public Shared Dgv_ByOneSup As DataGridView
    Public Shared DGV_DueDate As DataGridView
    Public Shared DGV_Point As DataGridView
    Dim isAllFilter As Boolean
    Dim pAID As Integer
    Public Sub New()
        If (System.Threading.Thread.CurrentThread.GetApartmentState() <> ApartmentState.STA) Then
            'Throw New Exception("UCRegisterItem must be created on STA thread")
            Exit Sub
        End If
        InitializeComponent()
        U = Me
    End Sub

    Private Sub MenuStrip1_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip1.MouseLeave
        MenuStrip1.Hide()
    End Sub
    Private Sub MenuStrip1_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip1.Paint
        Form_Gradient(Me.MenuStrip1, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub

    Private Sub MenuStrip3_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip3.MouseLeave
        MenuStrip3.Hide()
    End Sub
    Private Sub MenuStrip3_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip3.Paint
        Form_Gradient(Me.MenuStrip3, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub MenuStrip4_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip4.MouseLeave
        MenuStrip4.Hide()
    End Sub
    Private Sub MenuStrip4_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip4.Paint
        Form_Gradient(Me.MenuStrip4, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGV_Cust_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGVCust.MouseClick
        Try
            If DGVCust.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGVCust.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGVCust.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGVCust.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        Select Case cboRptType.Text
                            Case "Customer"
                                MenuStrip1.Location = New Point(e.X, e.Y + 30)
                                MenuStrip1.Show()
                            Case "Delivery"
                                MenuStrip3.Location = New Point(e.X, e.Y + 30)
                                MenuStrip3.Show()
                                'Case "Other", "ဝန်ထမ်း", "Bank"
                            Case Else
                                MenuStrip4.Location = New Point(e.X, e.Y + 30)
                                MenuStrip4.Show()
                        End Select
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub MenuStrip2_MouseLeave(ByVal sender As Object, ByVal e As System.EventArgs) Handles MenuStrip2.MouseLeave
        MenuStrip2.Hide()
    End Sub
    Private Sub MenuStrip2_Paint(ByVal sender As Object, ByVal e As System.Windows.Forms.PaintEventArgs) Handles MenuStrip2.Paint
        Form_Gradient(Me.MenuStrip2, e, Color1, Color2, Drawing2D.LinearGradientMode.BackwardDiagonal)
    End Sub
    Private Sub DGVSup_MouseClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles DGVSup.MouseClick
        Try
            If DGVSup.Rows.Count > 0 Then
                Dim hitTestInfo As DataGridView.HitTestInfo
                Dim RIndex As Integer = DGVSup.Rows.GetRowCount(DataGridViewElementStates.Displayed)
                Dim IndexRow As Integer
                If RIndex > 0 Then
                    For i As Integer = 0 To RIndex - 1
                        IndexRow = DGVSup.CurrentRow.Index
                    Next
                End If
                If (e.Button = Windows.Forms.MouseButtons.Right) Then
                    hitTestInfo = DGVSup.HitTest(e.X, e.Y)
                    If (hitTestInfo.Type = DataGridViewHitTestType.Cell And hitTestInfo.RowIndex = IndexRow) Then
                        MenuStrip2.Location = New Point(e.X, e.Y + 30)
                        MenuStrip2.Show()
                    End If
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Public Sub LoadIni()
        MstLedger.Hide()
        isAllFilter = False
        pAID = 0
        DGV_DueDate.Visible = False
        Dgv_ByOneSup.Visible = False
        DGV_Oth.Visible = False
        DGV_Point.Visible = False
        DGV_Cust.Visible = False
        pnlAllSC.Visible = False
        Dgv_ByOne.Visible = False
        Dgv_Sup.Visible = True

        txtSDate.Visible = False
        PictureBox4.Visible = False
        txtEDate.Visible = False
        PictureBox3.Visible = False

        If Std_Currency <> "" Then
            Dgv_ByOneSup.Columns(7).HeaderText = "သင့်ငွေ (" & Std_Currency & ")"
            Dgv_ByOneSup.Columns(10).HeaderText = "ပေးငွေ (" & Std_Currency & ")"

            Dgv_Sup.Columns(6).HeaderText = "စာရင်းဖွင့် (" & Std_Currency & ")"
            Dgv_Sup.Columns(8).HeaderText = "ပေးရန်ကျန် (" & Std_Currency & ")"
            Dgv_Sup.Columns(10).HeaderText = "ရရန်ကျန် (" & Std_Currency & ")"
        End If
        AddTitle()

        If x_VrInPoint = True Then
            DGV_DueDate.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(6).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(7).DefaultCellStyle.Format = "N2"
            DGV_DueDate.Columns(8).DefaultCellStyle.Format = "N2"

            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_Sup.Columns(10).DefaultCellStyle.Format = "N2"

            Dgv_ByOne.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByOne.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByOne.Columns(8).DefaultCellStyle.Format = "N2"

            DGV_Cust.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(6).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(7).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(8).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(9).DefaultCellStyle.Format = "N2"
            DGV_Cust.Columns(15).DefaultCellStyle.Format = "N2"

            DGV_Oth.Columns(5).DefaultCellStyle.Format = "N2"
            DGV_Oth.Columns(6).DefaultCellStyle.Format = "N2"

            Dgv_ByOneSup.Columns(6).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(7).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(8).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(9).DefaultCellStyle.Format = "N2"
            Dgv_ByOneSup.Columns(10).DefaultCellStyle.Format = "N2"

            DGV_Point.Columns(3).DefaultCellStyle.Format = "N2"
            DGV_Point.Columns(4).DefaultCellStyle.Format = "N2"
        Else
            DGV_DueDate.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(6).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(7).DefaultCellStyle.Format = "N0"
            DGV_DueDate.Columns(8).DefaultCellStyle.Format = "N0"

            Dgv_Sup.Columns(5).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_Sup.Columns(10).DefaultCellStyle.Format = "N0"

            Dgv_ByOne.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByOne.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByOne.Columns(8).DefaultCellStyle.Format = "N0"

            DGV_Cust.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(6).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(7).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(8).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(9).DefaultCellStyle.Format = "N0"
            DGV_Cust.Columns(15).DefaultCellStyle.Format = "N0"

            DGV_Oth.Columns(5).DefaultCellStyle.Format = "N0"
            DGV_Oth.Columns(6).DefaultCellStyle.Format = "N0"

            Dgv_ByOneSup.Columns(6).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(7).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(8).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(9).DefaultCellStyle.Format = "N0"
            Dgv_ByOneSup.Columns(10).DefaultCellStyle.Format = "N0"

            DGV_Point.Columns(3).DefaultCellStyle.Format = "N0"
            DGV_Point.Columns(4).DefaultCellStyle.Format = "N0"
        End If

        pnlAllSC.Location = New Point(txtFindBySelect.Location.X, txtFindBySelect.Location.Y + 30)

        MenuStrip1.Font = Ft11
        MenuStrip1.ForeColor = Color.White
        MenuStrip1.Items.Clear()
        MenuStrip1.Items.Add("profile ပြင်ရန်", Nothing, New EventHandler(AddressOf EditCustomer))
        MenuStrip1.Items.Add("profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelCustomer))
        MenuStrip1.Items.Add("xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx", Nothing, New EventHandler(AddressOf None))
        MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ရန်", Nothing, New EventHandler(AddressOf SetCreditLoss))
        MenuStrip1.Items.Add("အကြွေးဆုံးသတ်မှတ်ထားခြင်းကို ပယ်ဖျက်ရန်", Nothing, New EventHandler(AddressOf RemoveDB))
        MenuStrip1.Hide()

        MenuStrip2.Font = Ft11
        MenuStrip2.ForeColor = Color.White
        MenuStrip2.Items.Clear()
        MenuStrip2.Items.Add("ပြင်ရန်", Nothing, New EventHandler(AddressOf EditSupplier))
        MenuStrip2.Items.Add("ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelSupplier))
        MenuStrip2.Hide()

        MenuStrip3.Font = Ft11
        MenuStrip3.ForeColor = Color.White
        MenuStrip3.Items.Clear()
        MenuStrip3.Items.Add("Delivery Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf EditDeli))
        MenuStrip3.Items.Add("Delivery Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelDeli))
        MenuStrip3.Hide()

        MenuStrip4.Font = Ft11
        MenuStrip4.ForeColor = Color.White
        MenuStrip4.Items.Clear()
        MenuStrip4.Items.Add("Other Profile ပြင်ရန်", Nothing, New EventHandler(AddressOf EditOther))
        MenuStrip4.Items.Add("Other Profile ဖျက်ရန်", Nothing, New EventHandler(AddressOf DelOther))
        MenuStrip4.Hide()
        cboOthType.SelectedIndex = 0
    End Sub
    Private Sub DelOther()
        MenuStrip4.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to other customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                'Select Case cboRptType.Text
                '    Case "Other", "ဝန်ထမ်း"
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_otherUser_Opening", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblOProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "';")
                        SendNoti("", "Delete from TblOProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "'«")
                        DGV_Cust.Rows.Remove(DGV_Cust.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
                'Case "ဝန်ထမ်း"
                'Dim jsonObjectnew As New JObject()
                'jsonObjectnew("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
                'jsonObjectnew("RegKey") = RegKey
                'Dim jsonToSendnew As String = jsonObjectnew.ToString()
                'Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_Staff_Opening", jsonToSendnew)
                'If responseDictnew.ContainsKey("message") Then
                '    If responseDictnew("std") = 0 Then
                '        CreateTBL_Off("Delete from TblStfProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "';")
                '        SendNoti("", "Delete from TblStfProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "'«")
                '        DGV_Cust.Rows.Remove(DGV_Cust.CurrentRow)
                '    End If
                '    MsgBox(responseDictnew("message").ToString)
                'End If
                '    Case "Bank"
                '        Dim jsonObjectnew As New JObject()
                '        jsonObjectnew("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
                '        jsonObjectnew("RegKey") = RegKey
                '        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                '        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_Bank_Opening", jsonToSendnew)
                '        If responseDictnew.ContainsKey("message") Then
                '            If responseDictnew("std") = 0 Then
                '                CreateTBL_Off("Delete from TblBnkProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "';")
                '                SendNoti("", "Delete from TblBnkProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "'«")
                '                DGV_Cust.Rows.Remove(DGV_Cust.CurrentRow)
                '            End If
                '            MsgBox(responseDictnew("message").ToString)
                '        End If
                'End Select

            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EditOther()
        MenuStrip4.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOpeningOther
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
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
                    CName_ = dt.Rows(0).Item("CName").ToString
                    .txtName.Text = dt.Rows(0).Item("CName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                    Dim OpnAmt As Double = ChangeNumber(dt.Rows(0).Item("OpnAmt").ToString)    '   Ya Yan shi (-)
                    If OpnAmt > 0 Then
                        .txtYaAmt.Text = 0
                        .txtPayAmt.Text = Tp(OpnAmt)
                    Else
                        .txtYaAmt.Text = Tp((-1) * OpnAmt)
                        .txtPayAmt.Text = 0
                    End If
                    '********
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .ShowDialog()
                    LoadDgvAllCust()
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    'Select Case cboRptType.Text
    '    Case "Other", "ဝန်ထမ်း", "Bank"

    '    Case "ဝန်ထမ်း"
    '        With FrmStaffOpening
    '            Dim CName_ As String = ""
    '            Dim jsonObject As New JObject()
    '            jsonObject("RegKey") = RegKey
    '            jsonObject("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
    '            Dim jsonToSend As String = jsonObject.ToString()
    '            Dim dt As DataTable
    '            Dim api As ApiResult = PostJsonToApi_DT("UCOthOut/Edit_Staff_Profile", jsonToSend)
    '            If api.Success Then
    '                dt = api.Table
    '            Else
    '                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                Exit Sub
    '            End If
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                CName_ = dt.Rows(0).Item("CName").ToString
    '                .txtName.Text = dt.Rows(0).Item("CName").ToString
    '                .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
    '                .txtAddress.Text = dt.Rows(0).Item("Address").ToString
    '                .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
    '                Dim OpnAmt As Double = ChangeNumber(dt.Rows(0).Item("OpnAmt").ToString)
    '                If OpnAmt > 0 Then
    '                    .txtYaAmt.Text = 0
    '                    .txtPayAmt.Text = Tp(OpnAmt)
    '                Else
    '                    .txtYaAmt.Text = Tp((-1) * OpnAmt)
    '                    .txtPayAmt.Text = 0
    '                End If
    '                .AID.Text = dt.Rows(0).Item("AID").ToString
    '                .ShowDialog()
    '                Exit Sub
    '            End If
    '        End With
    '    Case "Bank"
    '        With FrmBankOpening
    '            Dim CName_ As String = ""
    '            Dim jsonObject As New JObject()
    '            jsonObject("RegKey") = RegKey
    '            jsonObject("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
    '            Dim jsonToSend As String = jsonObject.ToString()
    '            Dim dt As DataTable
    '            Dim api As ApiResult = PostJsonToApi_DT("UCOthOut/Edit_Bank_Profile", jsonToSend)
    '            If api.Success Then
    '                dt = api.Table
    '            Else
    '                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
    '                Exit Sub
    '            End If
    '            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
    '                CName_ = dt.Rows(0).Item("CName").ToString
    '                .txtName.Text = dt.Rows(0).Item("CName").ToString
    '                .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
    '                .txtAddress.Text = dt.Rows(0).Item("Address").ToString
    '                .txtOrgName.Text = dt.Rows(0).Item("CName").ToString
    '                Dim OpnAmt As Double = ChangeNumber(dt.Rows(0).Item("OpnAmt").ToString)
    '                If OpnAmt > 0 Then
    '                    .txtYaAmt.Text = 0
    '                    .txtPayAmt.Text = Tp(OpnAmt)
    '                Else
    '                    .txtYaAmt.Text = Tp((-1) * OpnAmt)
    '                    .txtPayAmt.Text = 0
    '                End If
    '                .AID.Text = dt.Rows(0).Item("AID").ToString
    '                .ShowDialog()
    '                Exit Sub
    '            End If
    '        End With
    'End Select
    Private Sub DelDeli()
        MenuStrip3.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to deli profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("title") = DGV_Cust.CurrentRow.Cells(1).Value.ToString
                jsonObjectnew("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Profile_Opening", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblDProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value.ToString() & "';" &
                                      "Delete from TblDMenProfile Where DAID = '" & DGV_Cust.CurrentRow.Cells(12).Value.ToString() & "';")
                        DGV_Cust.Rows.Remove(DGV_Cust.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub EditDeli()
        MenuStrip3.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOpeningDelivery
                Dim dt As DataTable
                dt = Api_DtTable("http://" & ApiUrl & "/api/Setting/Edit_Profile_Deli/" & DbName & "/" & DGV_Cust.CurrentRow.Cells(12).Value & "/" & RegKey)
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .txtName.Text = dt.Rows(0).Item("DName").ToString
                    .txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                    .txtAddress.Text = dt.Rows(0).Item("Address").ToString
                    .txtOrgName.Text = dt.Rows(0).Item("DName").ToString
                    .txtTown.Text = dt.Rows(0).Item("Town").ToString
                    .AID.Text = dt.Rows(0).Item("AID").ToString

                    Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                    If Amt_ > 0 Then
                        .txtPayAmt.Text = 0
                        .txtYaAmt.Text = Amt_
                    Else
                        .txtPayAmt.Text = (-1) * Amt_
                        .txtYaAmt.Text = 0
                    End If
                    .ShowDialog()
                    LoadDgvAllCust()
                    Exit Sub
                End If
            End With
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DelCustomer()
        MenuStrip2.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Del_Profile_Opening", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblCProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "';")
                        SendNoti("", "Delete from TblCProfile Where AID = '" & DGV_Cust.CurrentRow.Cells(12).Value & "'«")
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub EditCustomer()
        MenuStrip1.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOpeningCustomer
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = DGV_Cust.CurrentRow.Cells(12).Value.ToString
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
                    Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                    If Amt_ > 0 Then
                        .txtPayAmt.Text = 0
                        .txtYaAmt.Text = Amt_
                    Else
                        .txtPayAmt.Text = (-1) * Amt_
                        .txtYaAmt.Text = 0
                    End If
                    .ShowDialog()
                    LoadDgvAllCust()
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub None()
        MenuStrip1.Hide()
    End Sub
    Private Sub EditSupplier()
        MenuStrip2.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ပြင်မရပါ")
            Exit Sub
        End If
        Try
            With FrmOpeningSupplier
                Dim CName_ As String = ""
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("AID") = Dgv_Sup.CurrentRow.Cells(11).Value.ToString
                Dim jsonToSend As String = jsonObject.ToString()
                Dim dt As DataTable
                Dim api As ApiResult = PostJsonToApi_DT("Purchase/Edit_Profile_Supplier_2", jsonToSend)
                If api.Success Then
                    dt = api.Table
                Else
                    MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                    Exit Sub
                End If
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    FrmOpeningSupplier.ChkConsig.Enabled = False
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
                    Dim Amt_ As Double = dt.Rows(0).Item("OAmt")
                    If Amt_ > 0 Then
                        .txtOYaAmt.Text = 0
                        .txtOAmt.Text = Amt_
                    Else
                        .txtOYaAmt.Text = (-1) * Amt_
                        .txtOAmt.Text = 0
                    End If

                    Dim Amt_f As Double = dt.Rows(0).Item("FAmt")
                    If Amt_f > 0 Then
                        .txtOYaAmtF.Text = 0
                        .txtOAmtF.Text = Amt_f
                    Else
                        .txtOYaAmtF.Text = (-1) * Amt_f
                        .txtOAmtF.Text = 0
                    End If
                    .AID.Text = dt.Rows(0).Item("AID").ToString
                    .txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                    .ShowDialog()
                    LoadDgvAllSup()
                    'Get_SupplierCloudToOff()
                    Exit Sub
                End If
            End With
        Catch ex As Exception

        End Try
    End Sub
    Private Sub DelSupplier()
        MenuStrip2.Hide()
        If Intr_Condi = False Then
            MsgBox("Offline mode ဖြင့် ဖျက်မရပါ")
            Exit Sub
        End If
        Try
            Dim d2 As Integer = MessageBox.Show("You want to customer profile?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
            If d2 = 6 Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("AID") = Dgv_Sup.CurrentRow.Cells(11).Value.ToString
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Del_Profile_Supplier_Opening", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        CreateTBL_Off("Delete from TblSProfile Where AID = '" & Dgv_Sup.CurrentRow.Cells(11).Value & "';")
                        SendNoti("", "Delete from TblSProfile Where AID = '" & Dgv_Sup.CurrentRow.Cells(11).Value & "'«")
                        Dgv_Sup.Rows.Remove(Dgv_Sup.CurrentRow)
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub SetCreditLoss()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DGV_Cust.CurrentRow.Cells(12).Value.ToString
            If aid <> "" Then
                Dim Amt_Ya As Double = ChangeNumber(DGV_Cust.CurrentRow.Cells(10).Value.ToString)
                If Amt_Ya > 0 Then
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("aid") = aid
                    jsonObjectnew("Amt_Ya") = Amt_Ya.ToString
                    jsonObjectnew("MeText") = "အကြွေးဆုံးသတ်မှတ်ခြင်း"
                    jsonObjectnew("RegAcNo") = RegAcNo
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("LoginStore") = LoginStore
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLoss", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        If responseDictnew("std") = 0 Then
                            MsgBox("")
                        End If
                        MsgBox(responseDictnew("message").ToString)
                    End If
                Else
                    MsgBox("အကြွေးဆုံးသတ်မှတ်ရန် ရရန်ရှိ ငွေမရှိပါ။")
                End If

            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Sub RemoveDB()
        MenuStrip1.Hide()
        Try
            Dim aid As String = DGV_Cust.CurrentRow.Cells(12).Value.ToString
            If aid <> "" Then
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("aid") = aid
                jsonObjectnew("RegAcNo") = RegAcNo
                jsonObjectnew("RegKey") = RegKey
                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Cash/SetCreditLossReverse", jsonToSendnew)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        MsgBox("")
                    End If
                    MsgBox(responseDictnew("message").ToString)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
    Private Sub AddTitle()
        cboRptType.Items.Clear()
        cboRptType.Items.Add("Customer")
        cboRptType.Items.Add("Supplier")
        If is_Delivery Then cboRptType.Items.Add("Delivery")
        cboRptType.Items.Add("Other")
        cboRptType.Items.Add("ဝန်ထမ်း")
        cboRptType.Items.Add("Bank")
    End Sub
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .DefaultCellStyle.Font = Ft11
            .ColumnHeadersDefaultCellStyle.Font = Ft11

            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(102, 102, 102)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.White

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.BackColor = Color.White ' Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 38
        End With
    End Sub
    Private Sub UCCreditAll_Load(sender As Object, e As EventArgs) Handles Me.Load
        DesignDGV(DGVSup)
        DesignDGV(DgvByOne)
        DesignDGV(DGVCust)
        DesignDGV(DGVOth)
        DesignDGV(DgvByOneSup)
        DesignDGV(DGVDueDate)
        DesignDGV(DGVPoint)

        DGVPoint.Location = New Point(1, 98)
        DGVPoint.Width = 1092
        DGVPoint.Height = 511

        DGVDueDate.Location = New Point(1, 98)
        DGVDueDate.Width = 1092
        DGVDueDate.Height = 511

        DgvByOneSup.Location = New Point(1, 98)
        DgvByOneSup.Width = 1092
        DgvByOneSup.Height = 511

        DGVOth.Location = New Point(1, 98)
        DGVOth.Width = 1092
        DGVOth.Height = 511

        DGVSup.Location = New Point(1, 98)
        DGVSup.Width = 1092
        DGVSup.Height = 511

        DgvByOne.Location = New Point(1, 98)
        DgvByOne.Width = 1092
        DgvByOne.Height = 511

        DGVCust.Location = New Point(1, 98)
        DGVCust.Width = 1092
        DGVCust.Height = 511

        DGV_DueDate = Me.DGVDueDate
        Dgv_Sup = Me.DGVSup
        Dgv_ByOne = Me.DgvByOne
        DGV_Cust = Me.DGVCust
        DGV_Oth = Me.DGVOth
        Dgv_ByOneSup = Me.DgvByOneSup
        DGV_Point = Me.DGVPoint
        'pnlAllSC.Location = New Point(txtFindBySelect.Location.X, txtFindBySelect.Location.Y + 30)
        LoadTextFiles()
    End Sub
    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            FrmAddCustomer.cboDivision.Items.Clear()
            FrmAddCustomer.cboDivision.Items.AddRange(lines)
        End If
    End Sub
    Private Sub UIbyOneOrAll(ByVal v As Boolean)
        pnlAllSC.Visible = False
        txtSDate.Visible = v
        PictureBox4.Visible = v
        txtEDate.Visible = v
        PictureBox3.Visible = v
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        BtnOpening.Visible = False
        Select Case cboAllorByOne.Text
            Case "အားလုံး"
                FindByAll()
                BtnOpening.Visible = True
            Case "တစ်ဦးချင်း"
                FindByOne()
            Case "By Due Date"
                FindByDueDate()
            Case "Point History"
                UIbyOneOrAll(False)
                FindByPoint()
        End Select

        'If cboAllorByOne.Text = "တစ်ဦးချင်း" Then
        'Else
        'End If
    End Sub
    Private Sub FindByPoint()
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Find_Cust_Point_History", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If
        'AID Int IDENTITY(1, 1) Not NULL,
        'IDate Date,
        'Description NVARCHAR(200),
        'Amt_m FLOAT,
        'Amt_p FLOAT
        Try
            With DGV_Point
                .Visible = True
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                Dgv_ByOneSup.Visible = False
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 5
                    .Columns(0).DataPropertyName = "AID"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "Description"
                    .Columns(3).DataPropertyName = "Amt_m"
                    .Columns(4).DataPropertyName = "Amt_p"
                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း Point History"
            Rpt_Print_Dgv = DGV_Point

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try
    End Sub
    Private Sub FindByDueDate()
        Try
            Dim dt As DataTable
            dt = Api_DtTable("http://" & ApiUrl & "/api/Cash/FindByDueDate/" & DbName & "/" & RegKey & "/" & pAID)
            With DGV_DueDate
                .Visible = True
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 15
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "IDate"
                    .Columns(2).DataPropertyName = "VNo"
                    .Columns(3).DataPropertyName = "CName"
                    .Columns(4).DataPropertyName = "Qty"
                    .Columns(5).DataPropertyName = "DisTotal"
                    .Columns(6).DataPropertyName = "Total"
                    .Columns(7).DataPropertyName = "paidAmt"
                    .Columns(8).DataPropertyName = "BlcAmt"
                    .Columns(9).DataPropertyName = "Store"
                    .Columns(10).DataPropertyName = "CID"
                    .Columns(11).DataPropertyName = "DName"
                    .Columns(12).DataPropertyName = "DliAID"
                    .Columns(13).DataPropertyName = "DMenAID"
                    .Columns(14).DataPropertyName = "pQty"

                    Dim R As DataRow = dt.NewRow
                    'Dim r1 As Double = dt.Compute("SUM(Qty)", "")
                    Dim r2 As Double = dt.Compute("SUM(Total)", "")
                    Dim r3 As Double = dt.Compute("SUM(DisTotal)", "")
                    Dim r30 As Double = dt.Compute("SUM(TaxTotal)", "")
                    Dim r4 As Double = dt.Compute("SUM(paidAmt)", "")
                    Dim r5 As Double = dt.Compute("SUM(BlcAmt)", "")
                    R("VNo") = "Total"
                    'R("Qty") = r1
                    R("Total") = r2
                    R("DisTotal") = r3
                    R("paidAmt") = r4
                    R("BlcAmt") = r5
                    dt.Rows.Add(R)

                    .DataSource = dt
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    .Columns(5).Visible = False
                    'lbl_YaAmt.Text = Tp(CStr(r2))
                    'lblTotal.Text = Tp(CStr(r2))
                End If
            End With
            Rpt_Print_Label = "Customer Sale Due Date (" & txtFindBySelect.Text & ")"
            Rpt_Print_Dgv = DGV_DueDate
            Me.Cursor = Cursors.Arrow
            'PnlSupCust.Visible = False
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Me.Cursor = Cursors.Arrow
        End Try
    End Sub
    Private Sub FindByAll()
        Select Case cboRptType.Text
            Case "Customer", "Delivery", "Other", "ဝန်ထမ်း", "Bank"
                LoadDgvAllCust()
            Case "Supplier"
                LoadDgvAllSup()
        End Select
    End Sub
    Private Sub FindByOne()
        If pAID = 0 Then
            MsgBox("Find User First!")
            Exit Sub
        End If

        Find_CustDeli_ByOne()
    End Sub
    Private Sub Find_CustDeli_ByOne()
        Dim stDate As String = txtSDate.Value.ToString("yyyy-MM-dd")
        Dim edDate As String = txtEDate.Value.ToString("yyyy-MM-dd")
        Dim jsonObject As New JObject()
        jsonObject("RegKey") = RegKey
        jsonObject("pAID") = pAID
        jsonObject("cboRptType") = cboRptType.Text
        jsonObject("txtSDate") = stDate
        jsonObject("txtEDate") = edDate
        jsonObject("cboOthType") = cboOthType.Text
        Dim jsonToSend As String = jsonObject.ToString()
        Dim dt As DataTable
        Dim api As ApiResult = PostJsonToApi_DT("Cash/Find_CustDeli_ByOne_2", jsonToSend)
        If api.Success Then
            dt = api.Table
        Else
            MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
            Exit Sub
        End If

        Try
            Select Case cboRptType.Text
                Case "Customer", "Delivery"
                    With Dgv_ByOne
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        DGV_Point.Visible = False
                        Dgv_ByOneSup.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 11
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Barcode"
                            .Columns(4).DataPropertyName = "StockName"
                            .Columns(5).DataPropertyName = "Qty"
                            .Columns(6).DataPropertyName = "Total"
                            .Columns(7).DataPropertyName = "Dis"
                            .Columns(8).DataPropertyName = "Cash"
                            .Columns(9).DataPropertyName = "Remark"
                            .Columns(10).DataPropertyName = "Store"
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = Dgv_ByOne
                Case "Other", "ဝန်ထမ်း", "Bank"
                    With DGV_Oth
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        Dgv_ByOne.Visible = False
                        Dgv_ByOneSup.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 9
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Abt"
                            .Columns(4).DataPropertyName = "Title"
                            .Columns(5).DataPropertyName = "OutAmt"
                            .Columns(6).DataPropertyName = "InAmt"
                            .Columns(7).DataPropertyName = "Remark"
                            .Columns(8).DataPropertyName = "Store"
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = DGV_Oth
                Case "Supplier"
                    With Dgv_ByOneSup
                        .Visible = True
                        DGV_Cust.Visible = False
                        Dgv_Sup.Visible = False
                        DGV_Oth.Visible = False
                        DGV_Point.Visible = False
                        Dgv_ByOne.Visible = False
                        .DataSource = Nothing
                        If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                            .AutoGenerateColumns = False
                            .ColumnCount = 13
                            .Columns(0).DataPropertyName = "AID"
                            .Columns(1).DataPropertyName = "IDate"
                            .Columns(2).DataPropertyName = "VNo"
                            .Columns(3).DataPropertyName = "Barcode"
                            .Columns(4).DataPropertyName = "StockName"
                            .Columns(5).DataPropertyName = "Qty"
                            .Columns(6).DataPropertyName = "Total"
                            .Columns(7).DataPropertyName = "TotalF"
                            .Columns(8).DataPropertyName = "Dis"
                            .Columns(9).DataPropertyName = "Cash"
                            .Columns(10).DataPropertyName = "CashF"
                            .Columns(11).DataPropertyName = "Remark"
                            .Columns(12).DataPropertyName = "Store"
                            If Std_Currency <> "" Then
                                .Columns(7).Visible = True
                                .Columns(10).Visible = True
                            Else
                                .Columns(7).Visible = False
                                .Columns(10).Visible = False
                            End If
                            .DataSource = dt
                            .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                        End If
                    End With
                    Rpt_Print_Label = cboRptType.Text & " တစ်ဦးချင်း " & txtFindBySelect.Text
                    Rpt_Print_Dgv = Dgv_ByOneSup
            End Select

        Catch Ex As Exception
            MsgBox("Error: " & Ex.Message)
        End Try

    End Sub
    Private Sub cboAllorByOne_DropDownClosed(sender As Object, e As EventArgs) Handles cboAllorByOne.DropDownClosed
        Select Case cboAllorByOne.Text
            Case "အားလုံး"
                UIbyOneOrAll(False)
                Dgv_ByOne.Visible = False
                DGV_DueDate.Visible = False
                If cboRptType.Text = "Supplier" Then
                    Dgv_Sup.Visible = True
                    DGV_Cust.Visible = False
                Else
                    DGV_Cust.Visible = True
                    Dgv_Sup.Visible = False
                End If
            Case "တစ်ဦးချင်း"
                UIbyOneOrAll(True)
                DGV_DueDate.Visible = False
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = True
                Dgv_ByOneSup.Visible = True
            Case "By Due Date"
                UIbyOneOrAll(False)
                DGV_DueDate.Visible = True
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOne.Visible = False
                Dgv_ByOneSup.Visible = False
            Case "Point History"
                UIbyOneOrAll(False)
                DGV_DueDate.Visible = False
                DGV_Cust.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = True
                Dgv_ByOne.Visible = False
                Dgv_ByOneSup.Visible = False
        End Select
        'If cboAllorByOne.Text = "အားလုံး" Then
        'Else
        'End If
        cboSearchType.SelectedIndex = 0
        txtFindBySelect.Text = ""
    End Sub

    Public Sub LoadDgvAllCust() 'ByVal v1 As String, ByVal str As String)
        Try
            Dim SrType As String = ""
            If txtFindBySelect.Text <> "" Then SrType = txtFindBySelect.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isAllFilter") = isAllFilter
            jsonObject("cboSearchType") = cboSearchType.Text
            jsonObject("txtFindBySelect") = SrType
            jsonObject("cboRptType") = cboRptType.Text
            jsonObject("cboOthType") = cboOthType.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/LoadDgvAllCust_2", jsonToSend) 'U_Type
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With DGV_Cust
                .Visible = True
                Dgv_ByOne.Visible = False
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                .DataSource = Nothing
                If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 16
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "limitAmt"
                    .Columns(6).DataPropertyName = "OAmt"
                    .Columns(7).DataPropertyName = "OAmt_Pay"
                    .Columns(8).DataPropertyName = "PreExpOpening"
                    .Columns(9).DataPropertyName = "PreRcveOpening"
                    .Columns(10).DataPropertyName = "Amt_Ya"
                    .Columns(11).DataPropertyName = "Amt_Pay"
                    .Columns(12).DataPropertyName = "AID"
                    .Columns(13).DataPropertyName = "Remark"
                    .Columns(14).DataPropertyName = "U_Type"
                    .Columns(15).DataPropertyName = "PointAmt"

                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt_Ya)", "")
                    Dim r1 As Double = dt.Compute("SUM(OAmt)", "")
                    Dim r2 As Double = dt.Compute("SUM(OAmt_Pay)", "")
                    Dim r3 As Double = dt.Compute("SUM(Amt_Pay)", "")
                    Dim r4 As Double = dt.Compute("SUM(PreExpOpening)", "")
                    Dim r5 As Double = dt.Compute("SUM(PreRcveOpening)", "")

                    R("Address") = "Total"
                    R("Amt_Ya") = r0
                    R("OAmt") = r1
                    R("OAmt_Pay") = r2
                    R("Amt_Pay") = r3
                    R("PreExpOpening") = r4
                    R("PreRcveOpening") = r5
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                    Select Case cboRptType.Text
                        Case "Customer"
                            .Columns(4).Visible = True
                            .Columns(5).Visible = True

                            .Columns(6).Visible = False
                            .Columns(7).Visible = False

                            .Columns(8).Visible = False
                            .Columns(9).Visible = False

                            .Columns(10).Visible = True
                            .Columns(11).Visible = True

                            .Columns(13).Visible = True

                            .Columns(14).Visible = False
                            .Columns(15).Visible = True
                        Case "Delivery"
                            .Columns(4).Visible = False
                            .Columns(5).Visible = False

                            .Columns(6).Visible = False
                            .Columns(7).Visible = False

                            .Columns(8).Visible = False
                            .Columns(9).Visible = False

                            .Columns(13).Visible = False
                            .Columns(14).Visible = False
                            .Columns(15).Visible = False
                        Case "Other", "ဝန်ထမ်း", "Bank"
                            .Columns(4).Visible = False
                            .Columns(5).Visible = False

                            .Columns(6).Visible = False
                            .Columns(7).Visible = False

                            .Columns(8).Visible = True
                            .Columns(9).Visible = True

                            .Columns(10).Visible = True
                            .Columns(11).Visible = True

                            .Columns(13).Visible = False
                            .Columns(14).Visible = True
                            .Columns(15).Visible = False
                    End Select
                    'If DoSle_Std = "CustomerAll" Then
                    '    lblYaAmtKs.Text = Tp(CStr(r0))
                    'Else
                    '    lblPayAmtKs.Text = Tp(CStr(r0))
                    '    lblPayAmtC.Text = Tp(CStr(r2))
                    'End If
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " အားလုံး"
            Rpt_Print_Dgv = DGV_Cust
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Public Sub LoadDgvAllSup()
        Try
            Dim FindBySelect As String = ""
            If txtFindBySelect.Text <> "" Then FindBySelect = txtFindBySelect.Text
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("isAllFilter") = isAllFilter
            jsonObject("cboSearchType") = cboSearchType.Text
            jsonObject("txtFindBySelect") = FindBySelect

            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = PostJsonToApi_DT("Cash/LoadDgvAllSup_2", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            With Dgv_Sup
                .Visible = True
                Dgv_ByOne.Visible = False
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                .DataSource = Nothing
                If dt.Rows().Count > 0 Then
                    .AutoGenerateColumns = False
                    .ColumnCount = 13
                    .Columns(0).DataPropertyName = "Row"
                    .Columns(1).DataPropertyName = "SName"
                    .Columns(2).DataPropertyName = "PhNo"
                    .Columns(3).DataPropertyName = "Address"
                    .Columns(4).DataPropertyName = "TwnDivi"
                    .Columns(5).DataPropertyName = "OAmt"
                    .Columns(6).DataPropertyName = "FAmt"
                    .Columns(7).DataPropertyName = "Amt"
                    .Columns(8).DataPropertyName = "FrAmt"
                    If Std_Currency <> "" Then 'Dgv_Sup
                        .Columns(10).Visible = True
                        .Columns(8).Visible = True
                        .Columns(6).Visible = True
                    Else
                        .Columns(10).Visible = False
                        .Columns(8).Visible = False
                        .Columns(6).Visible = False
                    End If
                    .Columns(9).DataPropertyName = "YaYanAmt"
                    .Columns(10).DataPropertyName = "YaYanAmt_f"

                    .Columns(11).DataPropertyName = "AID"
                    .Columns(12).DataPropertyName = "Remark"
                    Dim R As DataRow = dt.NewRow
                    Dim r0 As Double = dt.Compute("SUM(Amt)", "")
                    Dim r2 As Double = dt.Compute("SUM(FrAmt)", "")
                    Dim p1 As Double = dt.Compute("SUM(OAmt)", "")
                    Dim p2 As Double = dt.Compute("SUM(FAmt)", "")
                    Dim y1 As Double = dt.Compute("SUM(YaYanAmt)", "")
                    Dim y2 As Double = dt.Compute("SUM(YaYanAmt_f)", "")

                    R("Address") = "Total"
                    R("Amt") = r0
                    R("FrAmt") = r2
                    R("OAmt") = p1
                    R("FAmt") = p2
                    R("YaYanAmt") = y1
                    R("YaYanAmt_f") = y2
                    dt.Rows.Add(R)
                    .DataSource = dt ' ds.Tables("E")
                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders

                    .DefaultCellStyle.WrapMode = DataGridViewTriState.True
                    .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
                    If .RowCount > 0 Then .Rows(.RowCount - 1).DefaultCellStyle.Font = Ft11b
                End If
            End With
            Rpt_Print_Label = cboRptType.Text & " အားလုံး"
            Rpt_Print_Dgv = Dgv_Sup
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Try
            isAllFilter = True
            txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
            txtFindBySelect.Focus()
            pAID = DataGridView1.CurrentRow.Cells(3).Value

        Catch ex As Exception
        End Try
        pnlAllSC.Visible = False
    End Sub
    Private Sub DataGridView1_KeyDown(sender As Object, e As KeyEventArgs) Handles DataGridView1.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    isAllFilter = True
                    txtFindBySelect.Text = DataGridView1.CurrentRow.Cells(0).Value
                    txtFindBySelect.Focus()
                    pAID = DataGridView1.CurrentRow.Cells(3).Value

                Catch ex As Exception
                End Try
                pnlAllSC.Visible = False
            Case Keys.Up
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 And DataGridView1.CurrentRow.Index = 0 Then
                    txtFindBySelect.Focus()
                End If
        End Select
    End Sub
    Private Sub txtSCAll_KeyDown(sender As Object, e As KeyEventArgs) Handles txtFindBySelect.KeyDown
        Select Case e.KeyData
            Case Keys.Down
                If pnlAllSC.Visible = True And DataGridView1.RowCount > 1 Then
                    DataGridView1.Focus()
                    DataGridView1.Rows(0).Selected = True
                End If
            Case Keys.Enter
                pnlAllSC.Visible = False

        End Select
    End Sub
    Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFindBySelect.TextChanged
        If isAllFilter Then
            isAllFilter = False
            Exit Sub
        End If
        pAID = 0
        If txtFindBySelect.Text <> "" Then
            pnlAllSC.Visible = True
            Select Case cboRptType.Text
                Case "Customer"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                        Case "မြို့အမည်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFindBySelect.Text & "%')  order by Town")
                    End Select
                Case "Supplier"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_Sup_All(txtFindBySelect.Text, "SName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_Sup_All(txtFindBySelect.Text, "PhNo")
                        Case "လိပ်စာ"
                            Find_List_Sup_All(txtFindBySelect.Text, "Address")
                        Case "မြို့အမည်"
                            Find_List_Sup_All(txtFindBySelect.Text, "Town")
                    End Select
                Case "Delivery"
                    'ဒီနေရာက စရန်
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFindBySelect.Text & "%')  order by DName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                    End Select
                Case "Other", "ဝန်ထမ်း", "Bank"
                    Select Case cboSearchType.Text
                        Case "အမည်"
                            Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFindBySelect.Text & "%')  order by CName")
                        Case "ဖုန်းနံပါတ်"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFindBySelect.Text & "%')  order by PhNo")
                        Case "လိပ်စာ"
                            Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFindBySelect.Text & "%')  order by Address")
                    End Select

            End Select
        Else
            pnlAllSC.Visible = False
        End If
    End Sub
    Private Sub AddComboTwn()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အမည်")
        cboSearchType.Items.Add("ဖုန်းနံပါတ်")
        cboSearchType.Items.Add("လိပ်စာ")
        cboSearchType.Items.Add("မြို့အမည်")
    End Sub
    Private Sub AddCombo()
        cboSearchType.Items.Clear()
        cboSearchType.Items.Add("အမည်")
        cboSearchType.Items.Add("ဖုန်းနံပါတ်")
        cboSearchType.Items.Add("လိပ်စာ")
    End Sub
    Private Sub Find_List_All(ByVal v1 As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(v1, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For j As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    With ds.Tables("A").Rows(j)
                        DataGridView1.Rows(j).Cells(0).Value = .Item("CName").ToString
                        DataGridView1.Rows(j).Cells(1).Value = .Item("PhNo").ToString
                        DataGridView1.Rows(j).Cells(2).Value = .Item("Address").ToString
                        DataGridView1.Rows(j).Cells(3).Value = .Item("AID")
                        DataGridView1.Rows(j).Height = 25
                    End With
                Next
            Else
                pnlAllSC.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub Find_List_Sup_All(ByVal v1 As String, ByVal clm As String)
        Try
            DataGridView1.Rows.Clear()
            Dim ds As New DataSet
            ds = New DataSet()
            Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter(sq, con_off)
            da.Fill(ds, "A")
            If ds.Tables("A").Rows().Count > 0 Then
                For i As Integer = 0 To ds.Tables("A").Rows().Count - 1
                    DataGridView1.Rows.Add()
                    DataGridView1.Rows(i).Cells(0).Value = ds.Tables("A").Rows(i).Item(clm) '"SName")
                    DataGridView1.Rows(i).Cells(1).Value = ds.Tables("A").Rows(i).Item("PhNo").ToString
                    DataGridView1.Rows(i).Cells(2).Value = ds.Tables("A").Rows(i).Item("Address").ToString
                    DataGridView1.Rows(i).Cells(3).Value = ds.Tables("A").Rows(i).Item("AID")
                    DataGridView1.Rows(i).Height = 25
                    'i += 1
                Next
            Else
                pnlAllSC.Visible = False
            End If
        Catch ex As Exception
            MsgBox("Error : " & ex.Message)
        End Try
    End Sub
    Private Sub AddDueDate()
        cboAllorByOne.Items.Clear()
        cboAllorByOne.Items.Add("တစ်ဦးချင်း")
        cboAllorByOne.Items.Add("အားလုံး")
        cboAllorByOne.Items.Add("By Due Date")
        cboAllorByOne.Items.Add("Point History")
    End Sub
    Private Sub Normal()
        cboAllorByOne.Items.Clear()
        cboAllorByOne.Items.Add("တစ်ဦးချင်း")
        cboAllorByOne.Items.Add("အားလုံး")
        'cboAllorByOne.Items.Add("Point History")
    End Sub
    Private Sub cboRptType_DropDownClosed(sender As Object, e As EventArgs) Handles cboRptType.DropDownClosed
        Select Case cboRptType.Text
            Case "Customer"
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                AddComboTwn()
                AddDueDate()
            Case "Supplier"
                AddComboTwn()
                Dgv_Sup.Visible = True
                DGV_Cust.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                Normal()
            Case "Delivery", "Other"
                AddCombo()
                DGV_Cust.Visible = True
                Dgv_Sup.Visible = False
                DGV_Oth.Visible = False
                DGV_Point.Visible = False
                Dgv_ByOneSup.Visible = False
                Normal()
        End Select
    End Sub

    Private Sub BtnOpening_Click(sender As Object, e As EventArgs) Handles BtnOpening.Click
        Select Case cboRptType.Text
            Case "Customer"
                FrmOpeningCustomer.ShowDialog()
                LoadDgvAllCust()
                Get_Customer()
            Case "Supplier"
                FrmOpeningSupplier.ShowDialog()
                LoadDgvAllSup()
                Get_SupplierCloudToOff()
            Case "Delivery"
                FrmOpeningDelivery.ShowDialog()
                LoadDgvAllCust()
                Get_Deli()
            Case "Other"
                MstLedger.Left = (Me.ClientSize.Width - MstLedger.Width) \ 2
                MstLedger.Top = (Me.ClientSize.Height - MstLedger.Height) \ 2
                MstLedger.Show()
            Case "ဝန်ထမ်း"
                FrmOpeningOther.type = "Staff"
                FrmOpeningOther.Text = "ဝန်ထမ်း စာရင်းဖွင့်ထည့်ရန်"
                FrmOpeningOther.ShowDialog()
                LoadDgvAllCust()
                Get_OtherName()

            Case "Bank"
                FrmOpeningOther.type = "Bank"
                FrmOpeningOther.Text = "Bank စာရင်းဖွင့်ထည့်ရန်"
                FrmOpeningOther.ShowDialog()
                LoadDgvAllCust()
                Get_OtherName()
        End Select

    End Sub

    Private Sub ToolStripMenuItem57_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem57.Click
        MstLedger.Hide()
    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        FrmOpeningOther.type = "Other"
        FrmOpeningOther.Text = "ရရန်ရှိ / ပေးရန်ရှိ စာရင်းဖွင့်ထည့်ရန်"
        FrmOpeningOther.ShowDialog()
        LoadDgvAllCust()
        Get_OtherName()
    End Sub

    Private Sub ToolStripMenuItem31_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem31.Click
        FrmOpeningOther.type = "PaYanShiExpense"
        FrmOpeningOther.Text = "ပေးရန်ရှိအသုံးစားရိတ် စာရင်းဖွင့်ထည့်ရန်"
        FrmOpeningOther.ShowDialog()
        LoadDgvAllCust()
        Get_OtherName()
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        FrmOpeningOther.type = "YaYanShiIncome"
        FrmOpeningOther.Text = "ရရန်ရှိဝင်ငွေ စာရင်းဖွင့်ထည့်ရန်"
        FrmOpeningOther.ShowDialog()
        LoadDgvAllCust()
        Get_OtherName()
    End Sub
End Class
