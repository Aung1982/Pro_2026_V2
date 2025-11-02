Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseEdit
    Dim UCPVr As UC_PVr = New UC_PVr
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim pOrgQty As Double = ChangeNumber(txtPOrgQty.Text)
        Dim eQty As Double = ChangeNumber(txtQty.Text)
        Dim defQty As Double = pOrgQty - eQty
        Dim S_Qty As Double = ChangeNumber(txtStockQty.Text)
        If defQty < 0 Then
            MsgBox("အရေအတွက်ကို တိုးယူ၍မရပါ။")
            Exit Sub
        ElseIf defQty = 0 Then
            MsgBox("ပြင်မည့် အရေအတွက်ထည့်ပါ။")
            Exit Sub
        End If
        If (defQty) > S_Qty Then
            MsgBox("ဆိုင်လက်ကျန်အရေအတွက်ထက် အဝယ်ပြင်သောအရေအတွက်ကများနေပါသည်။ ပြင်မရပါ")
            txtQty.Focus()
            txtQty.SelectAll()
            Exit Sub
        End If

        If is_StockQtyNoSale = False Then
            If Intr_Condi = True Then
                If txtBarcode.Text <> "" Then
                    '######################
                    'string BStr, string QStr,string SStr,string RegKey,string pAidStr,string pQtyStr
                    Dim jsonObjectnew As New JObject()
                    jsonObjectnew("BStr") = txtBarcode.Text
                    jsonObjectnew("QStr") = (defQty).ToString
                    jsonObjectnew("SStr") = txtStore.Text
                    jsonObjectnew("RegKey") = RegKey
                    jsonObjectnew("pAidStr") = txtpAID.Text
                    jsonObjectnew("pQtyStr") = (defQty).ToString
                    Dim jsonToSendnew As String = jsonObjectnew.ToString()
                    Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/PurchaseEdit", jsonToSendnew)
                    If responseDictnew.ContainsKey("message") Then
                        Dim Str As String = responseDictnew("message").ToString()
                        If Str <> "" Then
                            MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                            Exit Sub
                        End If
                    End If
                    '#################
                    'Dim BStr As String = txtBarcode.Text
                    'Dim QStr As String = (defQty).ToString
                    'Dim pQtyStr As String = (defQty).ToString
                    'Dim SStr As String = txtStore.Text
                    'Dim pAidStr As String = txtpAID.Text
                    'Dim Str As String = GetDataFromApi("http://" & ApiUrl & "/api/Purchase/PurchaseEdit/" & DbName & "/" & BStr & "/" & QStr & "/" & SStr & "/" & RegKey & "/" & pAidStr & "/" & pQtyStr)
                    'If Str <> "" Then
                    '    MsgBox("နုတ်မည့် အရေအတွက် မလုံလောက်ပါ Barcode " & Str)
                    '    Exit Sub
                    'End If
                End If
            End If
        End If
        UCPVr.EditQtyPurchase(eQty)
        Me.Close()

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class