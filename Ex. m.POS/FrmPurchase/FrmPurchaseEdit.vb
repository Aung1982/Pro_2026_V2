Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseEdit
    Dim UCPVr As UC_PVr = New UC_PVr
    Public isEdit As Integer
    Public isExpire As Boolean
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

        Dim orgPrice As Double = ChangeNumber(txtpOrgPrice.Text)
        Dim ePrice As Double = ChangeNumber(txtPPrice.Text)
        If orgPrice <> ePrice Then
            isEdit = 2
            'MsgBox("Exit Qty")
        End If

        If is_ExpiredUsed And isExpire Then
            isEdit = 3
            EditExpireDate()
        End If
        Me.Close()
    End Sub

    Private Sub EditExpireDate()
        Dim St_Dt As String = ""
        If AID_ <> "" And txt_Barcode <> "" And txt_Store <> "" Then
            If DateCheck(txtExpDay.Text, txtExpMonth.Text, txtExpYear.Text) = False Then
                'MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
                Exit Sub
            End If
            Dim n_D As Date = New Date(txtExpYear.Text, txtExpMonth.Text, txtExpDay.Text)
            St_Dt = New Date(txtExpYear.Text, txtExpMonth.Text, txtExpDay.Text)
            If n_D.ToString("yyyy-MM-dd") = txtOrgExpDate.Text Then
                MsgBox("Expired date တူနေသည်။")
                Exit Sub
            End If

            Dim eQty As Double = ChangeNumber(txt_PQty)
                Dim jsonObjectnew As New JObject()
                jsonObjectnew("ExpDt") = St_Dt
                jsonObjectnew("AID") = AID_
                jsonObjectnew("RegKey") = RegKey
                jsonObjectnew("txtOrgExpDate") = txtOrgExpDate.Text
                jsonObjectnew("SName") = txt_Barcode
                jsonObjectnew("Qty") = eQty
                jsonObjectnew("BStore") = txt_Store

                Dim jsonToSendnew As String = jsonObjectnew.ToString()
                Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetPPrice_EditPPrice", jsonToSendnew)
                Dim SqLite As String = GetPPrice_EditExp_Lite(txt_Barcode, eQty, txt_Store, St_Dt)
                If responseDictnew.ContainsKey("message") Then
                    If responseDictnew("std") = 0 Then
                        If SqLite <> "" Then CreateTBL_Off(SqLite)
                        'Me.Close()
                    End If
                MsgBox(responseDictnew("message").ToString())
                'Me.Close()
            End If
            End If
    End Sub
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
                            isEdit = 0
                            Exit Sub
                            'Else
                            '    Me.Close()
                        End If
                    End If
                End If
            End If
        End If
        isEdit = 1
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
        isEdit = 0

        pnlExp.Visible = is_ExpiredUsed
        'Label4.Visible = is_ExpiredUsed
        'txtOrgExpDate.Visible = is_ExpiredUsed
        'Label5.Visible = is_ExpiredUsed
        'txtExpDay.Visible = is_ExpiredUsed
        'txtExpMonth.Visible = is_ExpiredUsed
        'txtExpYear.Visible = is_ExpiredUsed
    End Sub

    Private Function GetPPrice_EditExp_Lite(ByVal SName As String, ByVal Qty As Double, ByVal BStore As String, ByVal ExpDt As String) As String
        Dim eDt As String = " and ExpDate =''"
        Dim ed_Dt As String = ExpDt
        If txtOrgExpDate.Text <> "" Then
            Dim expClm As String = ""

            Try
                Dim dtd() As String = txtOrgExpDate.Text.Split("/")
                Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0))
                expClm = xmlDate_0.ToString("yyyy-MM-dd") '"dd/MM/yyyy")
            Catch ex As Exception
                expClm = txtOrgExpDate.Text
            End Try
            eDt = " and ExpDate ='" & expClm & "'"
        Else
            eDt = ""
        End If
        If ExpDt <> "" Then
            Try
                Dim xmlDate_0 As DateTime = CDate(ExpDt)
                ExpDt = xmlDate_0.ToString("yyyy-MM-dd") '"dd/MM/yyyy")
            Catch ex As Exception

            End Try
        End If
        Dim lAID As Integer = GetString_to_ID_off("Select AID from TblPurchasePrice Where SName = '" & SName & "' and Store = '" & BStore & "' and Qty = '" & Qty & "'" & eDt & " LIMIT 1")
        If lAID > 0 Then
            Return "UPDATE TblPurchasePrice SET ExpDate =  '" & ed_Dt & "' WHERE AID = '" & lAID & "';"
        End If

        Dim Rtn As String = ""
        Dim OQty As Double = Qty
        Dim da1 As SQLiteDataAdapter
        Dim ds1 As New DataSet
        da1 = New SQLiteDataAdapter("Select Qty,AID,Price from TblPurchasePrice Where SName = '" & SName & "' and Store = '" & BStore & "' and Qty > 0 " & eDt & " Order By AID ASC", con_off)
        da1.Fill(ds1, "F")
        If ds1.Tables("F").Rows().Count > 0 Then
            For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
                If OQty > 0 Then
                    If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
                        If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET ExpDate =  '" & ed_Dt & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                        If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then
                            Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = '" & (ds1.Tables("F").Rows(i).Item("Qty") - OQty) & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                            Rtn = Rtn & "INSERT INTO TblPurchasePrice  (SName,Store,ExpDate,Qty) Values ('" & SName & "','" & BStore & "','" & ed_Dt & "','" & (OQty) & "');"
                        End If
                        Return Rtn
                    Else
                        OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
                        Rtn = Rtn & "UPDATE TblPurchasePrice SET ExpDate =  '" & ed_Dt & "' WHERE AID = '" & ds1.Tables("F").Rows(i).Item("AID") & "';"
                    End If
                Else
                    Return Rtn
                End If
            Next
        End If
        Return Rtn
    End Function

    Private Sub txtClrs()
        txtBarcode.Text = ""
        txtExpDay.Text = ""
        txtExpMonth.Text = ""
        txtExpYear.Text = ""
        txtOrgExpDate.Text = ""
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
    Private Sub txtExpDay_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpDay.MouseDown
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpMonth.MouseDown
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_MouseDown(sender As Object, e As MouseEventArgs) Handles txtExpYear.MouseDown
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub

    Private Sub txtExpDay_GotFocus(sender As Object, e As EventArgs) Handles txtExpDay.GotFocus
        If txtExpDay.Text = "ရက်" Then
            txtExpDay.Text = ""
        End If
    End Sub
    Private Sub txtExpMonth_GotFocus(sender As Object, e As EventArgs) Handles txtExpMonth.GotFocus
        If txtExpMonth.Text = "လ" Then
            txtExpMonth.Text = ""
        End If
    End Sub
    Private Sub txtExpYear_GotFocus(sender As Object, e As EventArgs) Handles txtExpYear.GotFocus
        If txtExpYear.Text = "နှစ်" Then
            txtExpYear.Text = ""
        End If
    End Sub
End Class