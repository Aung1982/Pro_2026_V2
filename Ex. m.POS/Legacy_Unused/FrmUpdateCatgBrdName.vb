Imports System.Security.Cryptography
Imports Microsoft.AspNetCore.SignalR.Client
Imports Microsoft.Office.Interop.Excel
Imports Newtonsoft.Json.Linq

Public Class FrmUpdateCatgBrdName
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                doStore()
        End Select
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        doStore()
    End Sub
    Private Sub doStore()
        Dim TblName As String = ""
        Dim StName As String = UnUsedRemove(txtName.Text)

        If StName = "" Then
            MsgBox("Fill Data Complete!")
            Exit Sub
        End If

        Dim StUpdSqLiteOth As String = ""
        'Dim b As String = ""
        Dim Sq_Lite As String = ""
        Dim Std As String = ""
        Dim Upd_AID As Integer = 0
        Select Case FrmEditCatgBrdN.cboType.Text
            Case "အမျိုးအစား"
                Std = GetID_to_String_off("SELECT AID FROM TblCatg  WHERE Catg = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblCatg Set Catg = '" & txtName.Text & "' Where AID = '" & Std & "'«" &
             "Update TblStock Set Catg = '" & txtName.Text & "' Where Catg = '" & txtOName.Text & "'«"

            Case "အမျိုးအစား ခွဲ"
                Std = GetID_to_String_off("SELECT AID FROM TblCatg  WHERE SubCatg = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblCatg Set SubCatg = '" & txtName.Text & "' Where AID = '" & Std & "'«"

            Case "Brand Name"
                Std = GetID_to_String_off("SELECT AID FROM TblBrdnName  WHERE BrdnName = '" & txtOName.Text & "' LIMIT 1")
                Sq_Lite = "Update TblBrdnName Set BrdnName = '" & txtName.Text & "' Where AID = '" & Std & "'«"

        End Select
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("cboType") = FrmEditCatgBrdN.cboType.Text
        jsonObjectnew("txtName") = txtName.Text
        jsonObjectnew("txtOName") = txtOName.Text
        jsonObjectnew("RegKey") = RegKey
        jsonObjectnew("RegAcNo") = RegAcNo
        jsonObjectnew("Std") = Std

        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Stock/doStore_UpdateCatgBdrName", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                If Sq_Lite <> "" Then
                    CreateTBL_Off(Sq_Lite.Replace("«", ";"))
                    SendNoti("", Sq_Lite)
                End If
                txtName.Text = ""
                FrmEditCatgBrdN.Load_data(FrmEditCatgBrdN.cboType.Text)
                txtOName.Text = ""
                Me.Close()
            End If
            MsgBox(responseDictnew("message").ToString)
        End If
    End Sub
    Private Sub FrmUpdateCatgBrdName_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class