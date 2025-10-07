Imports Newtonsoft.Json.Linq
Imports System.Runtime.ConstrainedExecution

Public Class FrmSetExRate
    Private Sub txtAmt_KeyDown(sender As Object, e As KeyEventArgs) Handles txtAmt.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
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

                    End If
                    MsgBox(responseDictnew("message"))
                End If

                'Dim c() As String = GetString_to_Double2Val("Select Top(1) Amt,AID From TblCurrency Order by AID DESC")
                'Currency_Rate = c(0) ' GetString_to_ID_off("Select  Amt From TblCurrency Order by AID DESC LIMIT 1")
                'Currency_AID = c(1) 'GetString_to_ID_off("Select AID From TblCurrency Order by AID DESC LIMIT 1")

                ''Currency_Rate = GetString_to_ID("Select Top 1 Amt From TblCurrency  Order By AID DESC")
                ''Currency_AID = GetString_to_ID_off("Select Top 1 AID From TblCurrency  Order By AID DESC")

                UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
                Me.Close()
        End Select

    End Sub

    Private Sub FrmSetExRate_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtAmt.Text = CStr(Currency_Rate)
    End Sub
End Class