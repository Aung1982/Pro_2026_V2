Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class UCSupplierOpening
    Public Shared isYaYanShi As Boolean
    Public Sub txtClrs()
        txtAddress.Text = ""
        cboName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        cboCategory.Text = ""
        txtOpening.Text = ""
    End Sub
    Private Async Sub GetSupplier()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Name") = cboName.Text
            jsonObject("Type") = "Supplier"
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
                txtOrgName.Text = dt.Rows(0).Item("SName").ToString
                Dim OAmt As Double = dt.Rows(0).Item("OAmt")
                'If OAmt > 0 Then
                '    txtPayAmt.Text = Tp(OAmt)
                'Else
                '    txtYaAmt.Text = Tp(-1 * OAmt)
                'End If

                If isYaYanShi Then
                    txtOpening.Text = Tp(-1 * OAmt)
                Else
                    txtOpening.Text = Tp(OAmt)
                End If

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub LoadSupplier()
        cboName.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SName From TblSProfile", con_off)
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("SName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)
        cboName.DataSource = ds.Tables("E")
        cboName.DisplayMember = "SName"
    End Sub
    Private Sub Supplier()
        cboName.Text = UnUsedRemove(cboName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        cboCategory.Text = UnUsedRemove(cboCategory.Text)
        Dim aid_ As Integer = ChangeNumber(AID.Text)
        Dim isConsig As Integer = 0
        'If is_Consigment = True And ChkConsig.Checked = True Then
        '    isConsig = 1
        'End If
        If cboName.Text <> "" Then
            'Dim OpPayAmt As Double = ChangeNumber(txtPayAmt.Text)
            'Dim OpYaAmt As Double = ChangeNumber(txtYaAmt.Text)

            Dim SvAmt As Double = 0
            Dim OpPayAmt As Double = ChangeNumber(txtOpening.Text)
            If isYaYanShi Then
                SvAmt = (-1 * OpPayAmt)
            Else
                SvAmt = OpPayAmt
            End If
            'If OpPayAmt > 0 Then
            '    SvAmt = OpPayAmt
            'Else
            '    SvAmt = -1 * OpYaAmt
            'End If

            Dim SvAmtF As Double = 0

            Dim M_ As String = ""
            Dim sqLiteUpdate As String = ""
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = aid_

            jsonObjectnew("txtName") = cboName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            jsonObjectnew("isConsig") = isConsig.ToString
            jsonObjectnew("PAmt") = SvAmt.ToString
            jsonObjectnew("YAmt") = SvAmtF.ToString
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("Category") = cboCategory.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Purchase/Add_SupplierSub", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    Dim StdCatg As String = GetID_to_String_off("SELECT Category FROM TblCusSupCatg  WHERE  UPPER(Category) = UPPER('" & cboCategory.Text &
                                                                "') and UPPER(Type) = UPPER('Cust') LIMIT 1")
                    If StdCatg = "" Then
                        CreateTBL_Off("INSERT INTO TblCusSupCatg (Category,Type) values ('" & cboCategory.Text & "','Cust');")
                        LoadCustCatg()
                    End If
                    If aid_ = 0 Then
                        Get_SupplierCloudToOff()
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()
                Dim id_ As Integer = ChangeNumber(AID.Text)
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Public Sub LoadIni()
        txtClrs()
        LoadCustCatg()
        LoadSupplier()
        If isYaYanShi Then
            lblOpening.Text = "စာရင်းဖွင့် ရရန်ရှိ"
        Else
            lblOpening.Text = "စာရင်းဖွင့် ပေးရန်ရှိ"
        End If
    End Sub
    Private Sub cboName_KeyDown(sender As Object, e As KeyEventArgs) Handles cboName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    If cboName.Text <> "" Then
                        txtClrsOther()
                        Me.Cursor = Cursors.WaitCursor
                        GetSupplier()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
        End Select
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
    Public Sub txtClrsOther()
        txtAddress.Text = ""
        'cboName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        'ChkConsig.Checked = False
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
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Supplier()
    End Sub
End Class
