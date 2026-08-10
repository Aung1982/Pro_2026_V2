Imports System.Security.Cryptography
Imports Newtonsoft.Json.Linq
'Imports System.Reflection

Public Class FrmStore
    Private Sub DesignDGV(ByVal dgv As DataGridView)
        With dgv
            .BorderStyle = BorderStyle.None
            .DefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.Font = Ft14
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(216, 216, 216) '238, 238, 238)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White ' Color.FromArgb(247, 247, 247) ' Color.WhiteSmoke

            .GridColor = Color.FromArgb(190, 190, 190)
            .DefaultCellStyle.BackColor = Color.White 'Color.FromArgb(218, 218, 218)
            .DefaultCellStyle.ForeColor = Color.Black
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 250, 250)  'Color.WhiteSmoke ' Color.FromArgb(212, 228, 243)
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .RowTemplate.Height = 60
        End With
    End Sub
    Private Sub FrmStore_Load(sender As Object, e As EventArgs) Handles Me.Load
        loadDGV()
        DesignDGV(DgvEdit)

    End Sub

    Public Async Sub loadDGV()
        DgvEdit.Rows.Clear()
        Try
            Dim dt As DataTable
            dt = Await Api_DtTable(HttpPrefix & "/api/Setting/loadDGV_Store/" & DbName & "/" & RegKey)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For j As Integer = 0 To dt.Rows().Count - 1
                    DgvEdit.Rows.Add()
                    With dt.Rows(j)
                        DgvEdit.Rows(j).Cells(0).Value = .Item("Row").ToString
                        DgvEdit.Rows(j).Cells(1).Value = .Item("Store").ToString
                        DgvEdit.Rows(j).Cells(4).Value = .Item("AID").ToString
                    End With
                Next
                DgvEdit.DefaultCellStyle.WrapMode = DataGridViewTriState.True
                DgvEdit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        End Try
    End Sub

    Private Sub BtnDelivery_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Me.Close()
    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DgvEdit.CellFormatting
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            e.Value = My.Resources.Resources.Edit_last_edit
            e.FormattingApplied = True
        ElseIf DgvEdit.Columns(e.ColumnIndex).Name = "Column2" Then
            e.Value = My.Resources.Resources.delete_7_2026
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvEdit.CellClick
        If e.RowIndex < 0 Then Exit Sub
        If DgvEdit.Columns(e.ColumnIndex).Name = "Column1" Then
            Try
                'With FrmAddStore
                If DgvEdit.CurrentRow.Cells(1).Value = "Main Store" Then
                    MsgBox("Main Store အား ပြင်/ဖျက် မရပါ။")
                    Exit Sub
                End If
                txtStore.Text = DgvEdit.CurrentRow.Cells(1).Value
                txtOName.Text = DgvEdit.CurrentRow.Cells(1).Value
                AID.Text = DgvEdit.CurrentRow.Cells(4).Value
                txtStore.Focus()
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        ElseIf DgvEdit.Columns(e.ColumnIndex).Name = "Column2" Then
            Try
                Dim d2 As Integer = MessageBox.Show("You want to Delete?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation)
                If d2 = 6 Then
                    'Dim StSDrt As String = ""
                    Dim AID_ As Integer = ChangeNumber(DgvEdit.CurrentRow.Cells(4).Value.ToString)
                    Dim Name_ As String = DgvEdit.CurrentRow.Cells(1).Value ' txtOName.Text
                    If Name_ = "Main Store" Then
                        MsgBox("Main Store အား ဖျက်မရပါ။")
                        Exit Sub
                    End If

                    If AID_ > 0 Then
                        If LoginStore = Name_ Then
                            MsgBox("လက်ရှိအသုံးပြုနေသော ဆိုင်/ဂိုထောင် ဖြစ်သည် ဖျက်မရပါ။")
                            Exit Sub
                        End If
                        If Name_ = "Main Store" Then
                            MsgBox("Main Store အား ဖျက်မရပါ။")
                            Exit Sub
                        End If
                        Dim jsonObjectnew As New JObject()
                        jsonObjectnew("AID") = AID_.ToString
                        jsonObjectnew("Name_") = Name_
                        jsonObjectnew("RegKey") = RegKey
                        jsonObjectnew("RegAcNo") = RegAcNo
                        Dim jsonToSendnew As String = jsonObjectnew.ToString()
                        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Del_Store", jsonToSendnew)
                        If responseDictnew.ContainsKey("message") Then
                            If responseDictnew("std") = 0 Then
                                DgvEdit.Rows.Remove(DgvEdit.CurrentRow)
                            End If
                            Dim Sq_Lite As String = "Delete from TblStore Where Store = '" + Name_ + "'«"
                            CreateTBL_Off(Sq_Lite.Replace("«", ";"))
                            SendNoti("Store", Sq_Lite)
                            MsgBox(responseDictnew("message").ToString)
                        End If
                    Else
                        MsgBox("Invalid Delete!")
                    End If
                End If
            Catch ex As Exception

            End Try
        End If
    End Sub
    '======================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        doStore()
    End Sub
    Private Sub doStore()
        Dim TblName As String = ""
        Dim StName As String = UnUsedRemove(txtStore.Text)
        If StName = "Main Store" And AID.Text <> "" Then
            MsgBox("Main Store အား ပြင်မရပါ။")
            Exit Sub
        End If
        If StName = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If
        'Dim StUpdSqLiteOth As String = ""
        Dim Rnt As String = ""
        Dim Sq_Lite As String = ""
        'Dim Upd_AID As Integer = 0
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("StName") = StName
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegAcNo") = RegAcNo
        If txtOName.Text = "" Then
            jsonObjectnew("Std") = ""
        Else
            Dim Std As String = GetID_to_String_off("SELECT AID FROM TblStore  WHERE Store = '" & txtOName.Text & "' LIMIT 1")
            jsonObjectnew("Std") = Std
        End If
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Store_Add", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Sq_Lite = responseDictnew("sqlite").ToString
                If Sq_Lite <> "" Then
                    CreateTBL_Off(Sq_Lite.Replace("«", ";"))
                    AllStoreLoad()
                    SendNoti("Store", Sq_Lite)
                End If
                txtStore.Text = ""
                AID.Text = ""
                txtOName.Text = ""
                loadDGV()
                txtStore.Focus()
            End If
            MsgBox(responseDictnew("message").ToString)

        End If
    End Sub
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtStore.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
End Class