Imports Newtonsoft.Json.Linq

Public Class FrmIMEIEditPurchase
    Dim UCPVr As UC_PVr = New UC_PVr
    Private Async Sub txtImei_KeyDown(sender As Object, e As KeyEventArgs) Handles txtImei.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtImei.Text <> "" Then
                    Dim im As String = UnUsedRemove(txtImei.Text)
                    Dim haveIMEI As String = "" ' GetDataFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseIMEIKeyDown/" & DbName & "/" & RegKey & "/" & txtIMEI.Text)
                    Dim jsonObject As New JObject()
                    jsonObject("RegKey") = RegKey
                    jsonObject("txtBarcode") = txtImei.Text
                    Dim jsonToSend As String = jsonObject.ToString()
                    Dim api As ApiResult = Await PostJsonToApi_DT("Purchase/PurchaseIMEIKeyDown_2", jsonToSend)
                    If api.Success Then
                        haveIMEI = api.val_1
                    Else
                        MsgBox("Error: " & api.Message & " (Code: " & api.ErrorCode & ")")
                        Exit Sub
                    End If

                    If haveIMEI <> "" Then
                        haveIMEI = " Vou. No. " & haveIMEI
                        MsgBox("စာရင်းသွင်းပြီးသာ IMEI ဖြစ်ပါသည်။" & haveIMEI)
                        Exit Sub
                    End If
                    Dim vr As String = UCPVr.lblVrNo.Text
                    Dim bcode As String = UCPVr.Dgv_Refund.CurrentRow.Cells(8).Value.ToString
                    Dim oldImei As String = FrmPurchaseIMEI.SaleDgv.CurrentRow.Cells(0).Value.ToString
                    'Dim up As String = "Update TblStockIMEI Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and IMEI = N'" & oldImei & "';" &
                    '    "Update TblPurchaseIMEI Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vr & "' and IMEI = N'" & oldImei & "';" &
                    '       "Update TblSale Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and IMEI = N'" & oldImei & "';"
                    ''IMEI
                    '    If CreateTBL(up) Then
                    '        FrmPurchaseIMEI.SaleDgv.CurrentRow.Cells(0).Value = im
                    '        MsgBox("Update Complete!")
                    '        Me.Close()
                    '    End If
                    'Else
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("im") = im
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("bcode") = bcode
                    jsonObjectnew("vr") = vr
                    jsonObjectnew("oldImei") = oldImei

                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/IMEIEditPurchase_KeyDown", jsonToSendnew)
                    Dim std As Boolean
                    std = responseDictnew("std")
                    If std = True Then
                        FrmPurchaseIMEI.SaleDgv.CurrentRow.Cells(0).Value = im
                        MsgBox("Update Complete!")
                        Me.Close()

                    End If
                Else
                    MsgBox("Fill IMEI")
                End If
        End Select
    End Sub
End Class