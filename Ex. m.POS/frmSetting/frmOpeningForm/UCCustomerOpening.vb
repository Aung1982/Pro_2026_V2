'Public Class UCCustomerOpening
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCCustomerOpening
    Public Shared isYaYanShi As Boolean
    Public Sub txtClrs()
        txtAddress.Text = ""

        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        txtLAmt.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        cboCategory.Text = ""
    End Sub

    Private Sub uiBtnAdd_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Customer()
    End Sub
    Private Sub Customer()
        cboName.Text = UnUsedRemove(cboName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        cboCategory.Text = UnUsedRemove(cboCategory.Text)
        If cboName.Text <> "" Then
            Dim SvAmt As Double = 0
            If isYaYanShi Then
                SvAmt = ChangeNumber(txtOpening.Text)
            Else
                SvAmt = -1 * ChangeNumber(txtOpening.Text)
            End If
            Dim sqLiteUpdate As String = ""
            'Dim M_ As String = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = cboName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("SvAmt") = SvAmt.ToString
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("txtLAmt") = txtLAmt.Text
            jsonObjectnew("cboTown") = cboTown.Text
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("Category") = cboCategory.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Save_Customer", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    Dim StdCatg As String = GetID_to_String_off("SELECT Category FROM TblCusSupCatg  WHERE  UPPER(Category) = UPPER('" & cboCategory.Text &
                                                                "') and UPPER(Type) = UPPER('Cust') LIMIT 1")
                    If StdCatg = "" Then
                        CreateTBL_Off("INSERT INTO TblCusSupCatg (Category,Type) values ('" & cboCategory.Text & "','Cust');")
                        LoadCustCatg()
                    End If
                    If AID.Text = "" Then
                        Get_Customer()
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                cboName.Text = ""
                txtClrs()
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select Category From TblCusSupCatg Where Type = 'Cust'", con_off)
        da.Fill(ds, "A")

        Dim R As DataRow = ds.Tables("A").NewRow
        R("Category") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCategory.DataSource = ds.Tables("A")
        cboCategory.DisplayMember = "Category"
    End Sub

    'Private Sub FrmAddCustomer_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
    '    Dim aid_ As Integer = ChangeNumber(AID.Text)
    '    If aid_ = 0 Then
    '        Get_Customer()
    '        SendNoti("Customer", "")
    '    End If
    '    txtClrs()
    'End Sub

    Public Sub LoadIni()
        LoadCustomer()
        LoadCustCatg()
        If isYaYanShi Then
            lblOpening.Text = "စာရင်းဖွင့် ရရန်ရှိ"
        Else
            lblOpening.Text = "စာရင်းဖွင့် ပေးရန်ရှိ"
        End If
    End Sub
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "'")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

    Private Sub LoadCustomer()
        cboName.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("CName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)
        cboName.DataSource = ds.Tables("E")
        cboName.DisplayMember = "CName"
    End Sub

    Private Sub cboName_KeyDown(sender As Object, e As KeyEventArgs) Handles cboName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    If cboName.Text <> "" Then
                        txtClrs()
                        Me.Cursor = Cursors.WaitCursor
                        Get_Customer()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Async Sub Get_Customer()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Name") = cboName.Text
            jsonObject("Type") = "Customer"
            jsonObject("t") = ""
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Dim api As ApiResult = Await PostJsonToApi_DT("Cash/GetOpeningProfile", jsonToSend)
            If api.Success Then
                dt = api.Table
            Else
                MsgBox(api.Message & " (Code: " & api.ErrorCode & ")")
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = dt.Rows(0).Item("Division").ToString
                cboTown.Text = dt.Rows(0).Item("Town").ToString
                txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                txtLAmt.Text = Tp(dt.Rows(0).Item("limitAmt"))
                txtOrgName.Text = dt.Rows(0).Item("CName").ToString

                Dim OAmt As Double = dt.Rows(0).Item("OAmt")
                'If OAmt > 0 Then
                '    txtYaAmt.Text = Tp(OAmt)
                'Else
                '    txtPayAmt.Text = Tp(-1 * OAmt)
                'End If

                Dim SvAmt As Double = 0
                If isYaYanShi Then
                    'SvAmt = ChangeNumber(txtOpening.Text)
                    txtOpening.Text = Tp(OAmt)
                Else
                    txtOpening.Text = Tp(-1 * OAmt)
                End If

            Else
                cboName.Text = ""
                txtClrs()
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class

