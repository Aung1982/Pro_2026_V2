
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseEditExpire
#Region "Text Over lay"
    'Expire Date
    Private Sub txtExpDay_TextChanged(sender As Object, e As EventArgs) Handles txtExpDay.TextChanged
        If (txtExpDay.Text = "ရက်") Then
            txtExpDay.ForeColor = Color.Silver
            txtExpDay.Font = Ft12_I
        Else
            txtExpDay.ForeColor = Color.Black
            txtExpDay.Font = Ft14b
        End If
    End Sub
    Private Sub txtExpMonth_TextChanged(sender As Object, e As EventArgs) Handles txtExpMonth.TextChanged
        If (txtExpMonth.Text = "လ") Then
            txtExpMonth.ForeColor = Color.Silver
            txtExpMonth.Font = Ft12_I
        Else
            txtExpMonth.ForeColor = Color.Black
            txtExpMonth.Font = Ft14b
        End If
    End Sub
    Private Sub txtExpYear_TextChanged(sender As Object, e As EventArgs) Handles txtExpYear.TextChanged
        If (txtExpYear.Text = "နှစ်") Then
            txtExpYear.ForeColor = Color.Silver
            txtExpYear.Font = Ft12_I
        Else
            txtExpYear.ForeColor = Color.Black
            txtExpYear.Font = Ft14b
        End If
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim St_Dt As String = ""
        If AID.Text <> "" And txtSID.Text <> "" And txtStore.Text <> "" Then
            If DateCheck(txtExpDay.Text, txtExpMonth.Text, txtExpYear.Text) = False Then
                MsgBox("Expire Date ထည့်သွင်းရာတွင်မပြည့်စုံခြင်း (သို့) Date Format မှားနေပါသည် Format(DD/MM/YYYY)")
                Exit Sub
            End If
            St_Dt = New Date(txtExpYear.Text, txtExpMonth.Text, txtExpDay.Text)

            Dim eQty As Double = ChangeNumber(txtPQty.Text)
            'Dim ex_q As String = "Update TblPurchase Set ExpDate = '" & St_Dt & "' Where AID = '" & AID.Text & "' and rKey = '" & RegKey & "';"
            '    ex_q = ex_q & GetPPrice_EditPPrice(txtSID.Text, eQty, txtStore.Text, St_Dt)
            '    Dim SqLite As String = GetPPrice_EditExp_Lite(txtSID.Text, eQty, txtStore.Text, St_Dt)
            '    'Sqlite Sync အတွက် Function သီးသန့်ရေးရန်လို
            '    If ex_q <> "" Then
            '        If CreateTBL(ex_q) = True Then
            '            If SqLite <> "" Then CreateTBL_Off(SqLite)
            '            MsgBox("Expired Date ပြင်ပြီးပါပြီ။")
            '            Me.Close()
            '        Else
            '            MsgBox("Error")
            '        End If
            '    End If
            'End If
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("ExpDt") = St_Dt
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtOrgExpDate") = txtOrgExpDate.Text

            jsonObjectnew("SName") = txtSID.Text
            jsonObjectnew("Qty") = eQty
            jsonObjectnew("BStore") = txtStore.Text



            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/GetPPrice_EditPPrice", jsonToSendnew)

            Dim SqLite As String = GetPPrice_EditExp_Lite(txtSID.Text, eQty, txtStore.Text, St_Dt)



            If responseDictnew.ContainsKey("message") Then

                If responseDictnew("std") = 0 Then
                    If SqLite <> "" Then CreateTBL_Off(SqLite)
                    Me.Close()
                End If
                MsgBox(responseDictnew("message").ToString())
            End If
        End If
    End Sub

    Private Sub FrmPurchaseEditExpire_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtExpDay.Text = "ရက်"
        txtExpMonth.Text = "လ"
        txtExpYear.Text = "နှစ်"

        txtExpDay.ForeColor = Color.Silver
        txtExpDay.Font = Ft12_I

        txtExpMonth.ForeColor = Color.Silver
        txtExpMonth.Font = Ft12_I

        txtExpYear.ForeColor = Color.Silver
        txtExpYear.Font = Ft12_I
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
    'Private Function GetPPrice_EditPPrice(ByVal SName As String, ByVal Qty As Double, ByVal BStore As String, ByVal ExpDt As String) As String
    '    Dim eDt As String = " and ExpDate IS NULL"
    '    If txtOrgExpDate.Text <> "" Then
    '        Dim expClm As String = ""
    '        Try
    '            Dim dtd() As String = txtOrgExpDate.Text.Split("/")
    '            Dim xmlDate_0 = New DateTime(dtd(2), dtd(1), dtd(0)) '= CDate(txtOrgExpDate.Text)
    '            expClm = xmlDate_0
    '        Catch ex As Exception
    '            expClm = CDate(txtOrgExpDate.Text)
    '        End Try
    '        eDt = " and ExpDate ='" & expClm & "'"
    '    End If
    '    Dim lAID As Integer = GetString_to_ID("Select Top(1) AID from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty = '" & Qty & "'" & eDt & " Order By AID ASC")
    '    If lAID > 0 Then
    '        Return "UPDATE TblPurchasePrice SET ExpDate =  '" & ExpDt & "' WHERE AID = N'" & lAID & "' and rKey = '" & RegKey & "';"
    '    End If
    '    Dim Rtn As String = ""
    '    Dim OQty As Double = Qty
    '    Dim da1 As SqlDataAdapter
    '    Dim ds1 As New DataSet
    '    da1 = New SqlDataAdapter("Select   Qty,AID,Price from TblPurchasePrice Where SName = N'" & SName & "' and rKey = '" & RegKey & "' and Store = N'" & BStore & "' and Qty > 0 " & eDt & " Order By AID ASC", conn) ' and Store = N'" & St & "'
    '    da1.Fill(ds1, "F")
    '    If ds1.Tables("F").Rows().Count > 0 Then
    '        For i As Integer = 0 To ds1.Tables("F").Rows.Count - 1
    '            If OQty > 0 Then
    '                If ds1.Tables("F").Rows(i).Item("Qty") >= OQty Then
    '                    If ds1.Tables("F").Rows(i).Item("Qty") = OQty Then Rtn = Rtn & "UPDATE TblPurchasePrice SET ExpDate =  '" & ExpDt & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';" '"Delete From TblPurchasePrice  WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                    If ds1.Tables("F").Rows(i).Item("Qty") > OQty Then
    '                        Rtn = Rtn & "UPDATE TblPurchasePrice SET Qty = '" & (ds1.Tables("F").Rows(i).Item("Qty") - OQty) & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                        Rtn = Rtn & "INSERT INTO TblPurchasePrice  (SName,Store,ExpDate,Qty,rKey) Values (N'" & SName & "',N'" & BStore & "','" & ExpDt & "','" & (OQty) & "','" & RegKey & "');"
    '                    End If
    '                    Return Rtn
    '                Else
    '                    OQty = OQty - ds1.Tables("F").Rows(i).Item("Qty")
    '                    Rtn = Rtn & "UPDATE TblPurchasePrice SET ExpDate =  '" & ExpDt & "' WHERE AID = N'" & ds1.Tables("F").Rows(i).Item("AID") & "' and rKey = '" & RegKey & "';"
    '                End If
    '            Else
    '                Return Rtn
    '            End If
    '        Next
    '    End If
    '    Return Rtn
    'End Function

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
#End Region
End Class