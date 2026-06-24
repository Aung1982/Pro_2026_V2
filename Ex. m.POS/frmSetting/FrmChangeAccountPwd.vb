Imports Newtonsoft.Json.Linq

Public Class FrmChangeAccountPwd
    Dim UC_UsrAcc As UCPermission = New UCPermission
    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If txtName.Text = "" Or txtPwd.Text = "" Then
            MsgBox("Fill Data!")
            Exit Sub
        End If

        Dim jsonObjectnew As New JObject()
        jsonObjectnew("AID") = AID.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("txtPwd") = txtPwd.Text
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Edit_Password_Account", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                txtName.Text = ""
                txtPwd.Text = ""
                AID.Text = ""
                'Offline User အတွက်သာလိုအပ်သည်
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub



    Private Sub FrmChangeAccountPwd_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        UC_UsrAcc.loadUper()
    End Sub

    Private Sub FrmChangeAccountPwd_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.ControlBox = False
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        FrmAccSetStore.txtAcc.Text = AID.Text
        FrmAccSetStore.DgvCust.Rows.Clear()
        If txtStoreList.Text <> "" Then
            Dim st() As String = txtStoreList.Text.Split(New String() {" , "}, StringSplitOptions.None)
            For i As Integer = 0 To st.Count - 1
                FrmAccSetStore.DgvCust.Rows.Add()
                FrmAccSetStore.DgvCust.Rows(i).Cells(0).Value = i + 1
                FrmAccSetStore.DgvCust.Rows(i).Cells(1).Value = st(i)
            Next
        End If
        FrmAccSetStore.ShowDialog()
    End Sub
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click
        FrmCAtoStorePermission.txtAcc.Text = AID.Text
        FrmCAtoStorePermission.StoreList_ = txtStoreList.Text
        FrmCAtoStorePermission.DgvCust.Rows.Clear()
        'If txtAccList.Text <> "" Then
        '    Dim st() As String = txtAccList.Text.Split(New String() {" , "}, StringSplitOptions.None)
        '    For i As Integer = 0 To st.Count - 1
        '        FrmCAtoStorePermission.DgvCust.Rows.Add()
        '        FrmCAtoStorePermission.DgvCust.Rows(i).Cells(0).Value = i + 1
        '        FrmCAtoStorePermission.DgvCust.Rows(i).Cells(1).Value = st(i)
        '    Next
        'End If
        FrmCAtoStorePermission.ShowDialog()
    End Sub
End Class