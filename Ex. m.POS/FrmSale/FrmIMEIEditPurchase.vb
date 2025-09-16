Public Class FrmIMEIEditPurchase
    Dim UCPVr As UC_PVr = New UC_PVr
    Private Sub txtImei_KeyDown(sender As Object, e As KeyEventArgs) Handles txtImei.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If txtImei.Text <> "" Then
                    Dim im As String = UnUsedRemove(txtImei.Text)
                    Dim haveIMEI As String = GetID_to_String("Select Top(1)  VNo From TblPurchaseIMEI Where rKey = '" & RegKey & "' and IMEI = N'" & txtImei.Text & "' and isReturn ='0'")
                    If haveIMEI <> "" Then
                        haveIMEI = " Vou. No. " & haveIMEI
                        MsgBox("စာရင်းသွင်းပြီးသာ IMEI ဖြစ်ပါသည်။" & haveIMEI)
                        Exit Sub
                    End If
                    Dim vr As String = UCPVr.lblVrNo.Text
                    Dim bcode As String = UCPVr.Dgv_Refund.CurrentRow.Cells(8).Value.ToString
                    Dim oldImei As String = FrmPurchaseIMEI.SaleDgv.CurrentRow.Cells(0).Value.ToString
                    Dim up As String = "Update TblStockIMEI Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and IMEI = N'" & oldImei & "';" &
                        "Update TblPurchaseIMEI Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and VNo = N'" & vr & "' and IMEI = N'" & oldImei & "';" &
                           "Update TblSale Set IMEI = N'" & im & "' where rKey = '" & RegKey & "' and Barcode = N'" & bcode & "' and IMEI = N'" & oldImei & "';"
                    'IMEI
                    If CreateTBL(up) Then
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