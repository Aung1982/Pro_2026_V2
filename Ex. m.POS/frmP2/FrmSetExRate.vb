Imports Newtonsoft.Json.Linq
Imports System.Runtime.ConstrainedExecution

Public Class FrmSetExRate
    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                SetData()
                Me.Close()
        End Select

    End Sub
    Private Sub SetData()
        Currency_Rate = ChangeNumber(txtAmt.Text)
        'If Intr_Condi = True Then
        '    Dim M_ As String = "INSERT INTO TblCurrency (Amt,rKey) values ('" & Currency_Rate & "','" & RegKey & "');"
        '    CreateTBL(M_)
        'End If
        Dim jsonObjectnew As New JObject()
        jsonObjectnew("Currency_Rate") = Currency_Rate.ToString
        jsonObjectnew("RegKey") = RegKey
        Dim jsonToSendnew As String = jsonObjectnew.ToString()
        Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/SetExRate", jsonToSendnew)
        If responseDictnew.ContainsKey("message") Then
            If responseDictnew("std") = 0 Then
                Currency_Rate = responseDictnew("crate")
                Currency_AID = responseDictnew("cAid")
                SendNoti("Currency", "")
            End If
            MsgBox(responseDictnew("message"))
        End If
        FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
    End Sub
    Private Sub FrmSetExRate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAmt.Text = CStr(Currency_Rate)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SetData()
        Me.Close()
    End Sub
End Class