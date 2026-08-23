Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseEdit
    Dim UCPVr As UC_PVr = New UC_PVr
    'Public isEdit As Integer
    'Public isExpire As Boolean
    Public txt_StockQty, txt_Price, AID_, txt_Barcode, txt_Store, txt_PQty As String

    '1 Qty Edit
    '2 Price
    '3 Expire Date
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim pOrgQty As Double = ChangeNumber(txtPOrgQty.Text)
        Dim eQty As Double = ChangeNumber(txtQty.Text)
        If pOrgQty <> eQty Then
            EditQty()
            'MsgBox("Exit Qty")
        End If

        'Dim orgPrice As Double = ChangeNumber(txtpOrgPrice.Text)
        'Dim ePrice As Double = ChangeNumber(txtPPrice.Text)
        'If orgPrice <> ePrice Then
        '    isEdit = 2
        '    'MsgBox("Exit Qty")
        'End If


        Me.Close()
    End Sub

    'Private Sub EditExpireDate()
    '    Dim St_Dt As String = ""
    '    If AID_ <> "" And txt_Barcode <> "" And txt_Store <> "" Then
    '        If DateCheck(txtExpDay.Text, txtExpMonth.Text, txtExpYear.Text) = False Then
    '            'MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
    '            Exit Sub
    '        End If
    '        Dim n_D As Date = New Date(txtExpYear.Text, txtExpMonth.Text, txtExpDay.Text)
    '        St_Dt = New Date(txtExpYear.Text, txtExpMonth.Text, txtExpDay.Text)
    '        If n_D.ToString("yyyy-MM-dd") = txtOrgExpDate.Text Then
    '            MsgBox("Expired date တူနေသည်။")
    '            Exit Sub
    '        End If

    '        Dim eQty As Double = ChangeNumber(txt_PQty)
    '            Dim jsonObjectnew As New JObject()
    '            jsonObjectnew("ExpDt") = St_Dt
    '            jsonObjectnew("AID") = AID_
    '            jsonObjectnew("RegKey") = RegKey
    '            jsonObjectnew("txtOrgExpDate") = txtOrgExpDate.Text
    '            jsonObjectnew("SName") = txt_Barcode
    '            jsonObjectnew("Qty") = eQty
    '            jsonObjectnew("BStore") = txt_Store

    '            Dim jsonToSendnew As String = jsonObjectnew.ToString()
    '            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetPPrice_EditPPrice", jsonToSendnew)
    '            Dim SqLite As String = GetPPrice_EditExp_Lite(txt_Barcode, eQty, txt_Store, St_Dt)
    '            If responseDictnew.ContainsKey("message") Then
    '                If responseDictnew("std") = 0 Then
    '                    If SqLite <> "" Then CreateTBL_Off(SqLite)
    '                    'Me.Close()
    '                End If
    '            MsgBox(responseDictnew("message").ToString())
    '            'Me.Close()
    '        End If
    '        End If
    'End Sub
    Private Sub EditQty()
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
                            'isEdit = 0
                            Exit Sub
                            'Else
                            '    Me.Close()
                        End If
                    End If
                End If
            End If
        End If
        'isEdit = 1
        'UCPVr.EditQtyPurchase(eQty)
        '1 Qty Edit
        '2 Price
        '3 Expire Date
        'Me.Close()
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub FrmPurchaseEdit_Load(sender As Object, e As EventArgs) Handles Me.Load
        'isEdit = 0
        Me.ControlBox = False
    End Sub


    Private Sub txtClrs()
        txtBarcode.Text = ""
        txtpAID.Text = ""
        txtpOrgPrice.Text = ""
        txtPOrgQty.Text = ""
        'txtPPrice.Text = ""
        'txtQty.Text = ""
        txtStockQty.Text = ""
        txtStore.Text = ""
        txt_StockQty = ""
        txt_Price = ""
        AID_ = ""
        txt_Barcode = ""
        txt_Store = ""
        txt_PQty = ""
    End Sub

    Private Sub FrmPurchaseEdit_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        txtClrs()
    End Sub

End Class