Imports System.Data.SQLite
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Newtonsoft.Json.Linq

Public Class FrmOpeningProfile
    Private Sub cboDivision_TextChanged(sender As Object, e As EventArgs) Handles cboDivision.TextChanged
        Try
            If cboDivision.Text <> "" Then
                LoadComboxAID_off(cboTown, "Select  name From tbltownship where dvi_name = '" & cboDivision.Text & "'")
            End If
        Catch ex As Exception
            MsgBox("Message: " & ex.Message)
        End Try
    End Sub

    Private Sub cboProfile_TextChanged(sender As Object, e As EventArgs) Handles cboProfile.TextChanged
        lblLimit.Visible = False
        txtLAmt.Visible = False
        'ChkConsig.Visible = False
        cboCategory.Visible = False
        Label1.Visible = False
        txtAddress.Visible = False
        cboDivision.Visible = False
        cboTown.Visible = False
        txtRemark.Visible = False

        Label15.Visible = False
        Label3.Visible = False
        Label2.Visible = False
        Label6.Visible = False

        txtPayAmt.Visible = True
        Label7.Visible = True

        If cboProfile.Text = "Bank" Then
            txtYaAmt.Visible = False
            Label5.Visible = False
        Else
            txtYaAmt.Visible = True
            Label5.Visible = True
        End If

        txtClrs()
        Select Case cboProfile.Text
            Case "Customer"
                lblLimit.Visible = True
                txtLAmt.Visible = True
                cboCategory.Visible = True
                Label1.Visible = True
                txtAddress.Visible = True
                cboDivision.Visible = True
                cboTown.Visible = True
                txtRemark.Visible = True

                Label15.Visible = True
                Label3.Visible = True
                Label2.Visible = True
                Label6.Visible = True
            Case "Supplier"
                'ChkConsig.Visible = True
                cboCategory.Visible = True
                Label1.Visible = True
                txtAddress.Visible = True
                cboDivision.Visible = True
                cboTown.Visible = True
                txtRemark.Visible = True

                Label15.Visible = True
                Label3.Visible = True
                Label2.Visible = True
                Label6.Visible = True
        End Select
    End Sub
    Public Sub txtClrs()
        txtAddress.Text = ""
        cboName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        txtLAmt.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        cboCategory.Text = ""
        'ChkConsig.Checked = False
        txtPayAmt.Text = ""
        txtYaAmt.Text = ""
    End Sub
    Public Sub txtClrsOther()
        txtAddress.Text = ""
        'cboName.Text = ""
        txtPhNo.Text = ""
        AID.Text = ""
        txtRemark.Text = ""
        txtOrgName.Text = ""
        txtLAmt.Text = ""
        cboTown.Text = ""
        cboDivision.Text = ""
        'ChkConsig.Checked = False
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If cboProfile.Text = "" Then
            MsgBox("Select profile!")
            Exit Sub
        End If
        Select Case cboProfile.Text
            Case "Customer"
                Customer()
            Case "Supplier"
                Supplier()
            'Case "Delivery"
            '    Delivery()
            Case "Other"
                Other("Other")
            Case "ဝန်ထမ်း"
                Other("Staff")
            Case "Bank"
                Other("Bank")
            Case "ပေးရန်ရှိအသုံးစားရိတ်"
                Other("PaYanShiExpense")
            Case "ရရန်ရှိဝင်ငွေ"
                Other("YaYanShiIncome")

        End Select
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
            Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
            Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim SvAmt As Double = 0
            If PAmt > 0 Then
                SvAmt = -1 * PAmt
            Else
                SvAmt = YAmt
            End If
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""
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
                        'SendNoti("Customer", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()
                'Dim aid_ As Integer = ChangeNumber(AID.Text)
                'If aid_ > 0 Then
                '    Me.Close()
                'Else
                '    txtClrs()
                'End If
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
            Dim OpPayAmt As Double = ChangeNumber(txtPayAmt.Text)
            'Dim OpPayAmt_f As Double = ChangeNumber(txtOAmtF.Text)

            Dim OpYaAmt As Double = ChangeNumber(txtYaAmt.Text)
            'Dim OpYaAmt_f As Double = ChangeNumber(txtOYaAmtF.Text)

            Dim SvAmt As Double = 0
            If OpPayAmt > 0 Then
                SvAmt = OpPayAmt
            Else
                SvAmt = -1 * OpYaAmt
            End If
            Dim SvAmtF As Double = 0
            'If OpPayAmt_f > 0 Then
            '    SvAmtF = OpPayAmt_f
            'Else
            '    SvAmtF = -1 * OpYaAmt_f
            'End If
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
                        'Get_SupplierCloudToOff()
                        'SendNoti("Supplier", "")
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
                'If id_ > 0 Then
                '    Me.Close()
                'Else
                '    txtClrs()
                'End If
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Delivery()
        Dim PAmt As Double = ChangeNumber(txtPayAmt.Text)
        Dim YAmt As Double = ChangeNumber(txtYaAmt.Text)
        Dim SvAmt As Double = 0
        If PAmt > 0 Then
            SvAmt = -1 * PAmt
        Else
            SvAmt = YAmt
        End If
        cboName.Text = UnUsedRemove(cboName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        Dim sqLiteUpdate As String = ""
        If cboName.Text <> "" Then
            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = cboName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("bAmt") = SvAmt.ToString
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Setting/Deli_Add", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    If AID.Text = "" Then
                        Get_Deli()
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                    FrmDeli.LoadDeli()
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()
                'Dim aid_ As Integer = ChangeNumber(AID.Text)
                'If aid_ > 0 Then
                '    Me.Close()
                'Else
                '    txtClrs()
                'End If
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub
    Private Sub Other(ByVal t As String)
        cboName.Text = UnUsedRemove(cboName.Text)
        txtPhNo.Text = UnUsedRemove(txtPhNo.Text)
        txtAddress.Text = UnUsedRemove(txtAddress.Text)
        cboTown.Text = UnUsedRemove(cboTown.Text)
        cboDivision.Text = UnUsedRemove(cboDivision.Text)
        txtRemark.Text = UnUsedRemove(txtRemark.Text)
        If cboName.Text <> "" Then
            Dim sqLiteUpdate As String = ""
            Dim M_ As String = ""

            Dim OpnAmt As Double = 0
            Dim YaAmt As Double = ChangeNumber(txtYaAmt.Text)
            Dim PayAmt As Double = ChangeNumber(txtPayAmt.Text)

            If YaAmt > 0 Then
                OpnAmt = YaAmt
            ElseIf PayAmt > 0 Then
                OpnAmt = -1 * PayAmt
            End If

            Dim jsonObjectnew As New JObject()
            jsonObjectnew("AID") = AID.Text
            jsonObjectnew("txtName") = cboName.Text
            jsonObjectnew("RegKey") = RegKey
            jsonObjectnew("txtPhNo") = txtPhNo.Text
            jsonObjectnew("txtAddress") = txtAddress.Text
            jsonObjectnew("Type") = t
            jsonObjectnew("txtOrgName") = txtOrgName.Text
            jsonObjectnew("RegAcNo") = RegAcNo
            jsonObjectnew("OpnAmt") = OpnAmt.ToString
            jsonObjectnew("isOpening") = "1"
            jsonObjectnew("txtTown") = cboTown.Text
            jsonObjectnew("cboDivision") = cboDivision.Text
            jsonObjectnew("txtRemark") = txtRemark.Text
            Me.Cursor = Cursors.WaitCursor
            Dim jsonToSendnew As String = jsonObjectnew.ToString()
            Dim responseDictnew As Dictionary(Of String, Object) = PostJsonToApi("Sale/Other_UserAdd", jsonToSendnew)
            If responseDictnew.ContainsKey("message") Then
                If responseDictnew("std") = 0 Then
                    sqLiteUpdate = responseDictnew("sqlite").ToString
                    'New_Old = responseDictnew("new_old")
                    'If New_Old = 1 Then
                    '    'Get_OtherName()
                    '    'SendNoti("Other", "")
                    'Else
                    If AID.Text = "" Then
                        Get_OtherName()
                        'SendNoti("Customer", "")
                    Else
                        If sqLiteUpdate <> "" Then
                            CreateTBL_Off(sqLiteUpdate.Replace("«", ";"))
                            SendNoti("", sqLiteUpdate)
                        End If
                    End If
                End If
                MsgBox(responseDictnew("message").ToString)
                txtClrs()
                'Dim id_ As Integer = ChangeNumber(AID.Text)
                'If id_ > 0 Then
                '    Me.Close()
                'Else
                '    txtClrs()
                'End If
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub cboProfile_DropDownClosed(sender As Object, e As EventArgs) Handles cboProfile.DropDownClosed
        Select Case cboProfile.Text
            Case "Customer"
                LoadCustomer()
            Case "Supplier"
                LoadSupplier()
            'Case "Delivery"
            '    LoadDeli()
            Case "Other"
                LoadOther("Other")
            Case "ဝန်ထမ်း"
                LoadOther("Staff")
            Case "Bank"
                LoadOther("Bank")
            Case "ပေးရန်ရှိအသုံးစားရိတ်"
                LoadOther("PaYanShiExpense")
                'Other("PaYanShiExpense")
                ''PaYanShiExpense' 
            Case "ရရန်ရှိဝင်ငွေ"
                LoadOther("YaYanShiIncome")

        End Select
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
    Private Sub LoadDeli()
        cboName.DataSource = Nothing
        Dim bTable As DataTable = Get_DeliOff()
        Dim R As DataRow = bTable.NewRow
        R("DName") = ""
        bTable.Rows.InsertAt(R, 0)
        cboName.DataSource = bTable
        cboName.DisplayMember = "DName"
    End Sub
    Private Sub LoadOther(ByVal type As String)
        cboName.DataSource = Nothing
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblOProfile Where Type = '" & type & "'", con_off)
        da.Fill(ds, "E")
        Dim R As DataRow = ds.Tables("E").NewRow
        R("CName") = ""
        ds.Tables("E").Rows.InsertAt(R, 0)
        cboName.DataSource = ds.Tables("E")
        cboName.DisplayMember = "CName"
    End Sub


    Private Async Sub GetCustomer()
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
                'CName,PhNo,Address,OAmt,Remark,limitAmt,Town,Division
                'txtSCName.Text = dt.Rows(0).Item("CName").ToString
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = dt.Rows(0).Item("Division").ToString
                cboTown.Text = dt.Rows(0).Item("Town").ToString
                txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                txtLAmt.Text = Tp(dt.Rows(0).Item("limitAmt"))
                txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                Dim OAmt As Double = dt.Rows(0).Item("OAmt")
                If OAmt > 0 Then
                    txtYaAmt.Text = Tp(OAmt)
                Else
                    txtPayAmt.Text = Tp(-1 * OAmt)
                End If
            Else
                txtClrs()
                '    MsgBox("Customer not registed!")

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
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
                'SName,PhNo,Address,rKey,Remark,Town,isConsign,Division,OAmt
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = dt.Rows(0).Item("Division").ToString
                cboTown.Text = dt.Rows(0).Item("Town").ToString
                txtRemark.Text = dt.Rows(0).Item("Remark").ToString
                txtOrgName.Text = dt.Rows(0).Item("SName").ToString
                'If dt.Rows(0).Item("isConsign") = 1 Then
                '    ChkConsig.Checked = True
                'Else
                '    ChkConsig.Checked = False
                'End If

                Dim OAmt As Double = dt.Rows(0).Item("OAmt")
                If OAmt > 0 Then
                    txtPayAmt.Text = Tp(OAmt)
                Else
                    txtYaAmt.Text = Tp(-1 * OAmt)
                End If
                'Else
                '    MsgBox("Customer not registed!")

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub GetDelivery()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Name") = cboName.Text
            jsonObject("Type") = "Delivery"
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
                'TblDProfile (DName,PhNo,Address,rKey,Town,Division,Remark,OAmt
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = "" ' dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = "" ' dt.Rows(0).Item("Division").ToString
                cboTown.Text = "" 'dt.Rows(0).Item("Town").ToString
                txtRemark.Text = "" ' dt.Rows(0).Item("Remark").ToString
                txtOrgName.Text = dt.Rows(0).Item("DName").ToString
                Dim OAmt As Double = dt.Rows(0).Item("OAmt")
                If OAmt > 0 Then
                    txtYaAmt.Text = Tp(OAmt)
                Else
                    txtPayAmt.Text = Tp(-1 * OAmt)
                End If
                'Else
                '    MsgBox("Customer not registed!")

            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Async Sub GetOther(ByVal t As String)
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("Name") = cboName.Text
            jsonObject("Type") = "Other"
            jsonObject("t") = t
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
                'TblDProfile (DName,PhNo,Address,rKey,Town,Division,Remark,OAmt
                AID.Text = dt.Rows(0).Item("AID").ToString
                txtAddress.Text = "" ' dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                cboDivision.Text = "" ' dt.Rows(0).Item("Division").ToString
                cboTown.Text = "" 'dt.Rows(0).Item("Town").ToString
                txtRemark.Text = "" ' dt.Rows(0).Item("Remark").ToString
                txtOrgName.Text = dt.Rows(0).Item("CName").ToString
                Dim OAmt As Double = dt.Rows(0).Item("OpnAmt")
                'txtPayAmt.Text = Tp(OAmt)
                If OAmt > 0 Then
                    txtYaAmt.Text = Tp(OAmt)
                Else
                    txtPayAmt.Text = Tp(-1 * OAmt)
                End If
                If t = "Bank" Then
                    txtPayAmt.Text = Tp(OAmt)
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    'Private Sub cboName_DropDownClosed(sender As Object, e As EventArgs) Handles cboName.DropDownClosed
    '    If cboName.Text <> "" Then
    '        Select Case cboProfile.Text
    '            Case "Customer"
    '                GetCustomer()
    '            Case "Supplier"
    '                GetSupplier()
    '            Case "Delivery"
    '                GetDelivery()
    '            Case "Other"
    '                GetOther("Other")
    '            Case "ဝန်ထမ်း"
    '                GetOther("Staff")
    '            Case "Bank"
    '                GetOther("Bank")
    '            Case "ပေးရန်ရှိအသုံးစားရိတ်"
    '                GetOther("PaYanShiExpense")
    '            Case "ရရန်ရှိဝင်ငွေ"
    '                GetOther("YaYanShiIncome")
    '        End Select
    '    End If
    'End Sub

    Private Sub cboName_KeyDown(sender As Object, e As KeyEventArgs) Handles cboName.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                Try
                    If cboName.Text <> "" Then
                        txtClrsOther()
                        Me.Cursor = Cursors.WaitCursor
                        Select Case cboProfile.Text
                            Case "Customer"
                                GetCustomer()
                            Case "Supplier"
                                GetSupplier()
                            'Case "Delivery"
                            '    GetDelivery()
                            Case "Other"
                                GetOther("Other")
                            Case "ဝန်ထမ်း"
                                GetOther("Staff")
                            Case "Bank"
                                GetOther("Bank")
                            Case "ပေးရန်ရှိအသုံးစားရိတ်"
                                GetOther("PaYanShiExpense")
                            Case "ရရန်ရှိဝင်ငွေ"
                                GetOther("YaYanShiIncome")
                        End Select
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
        End Select
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub FrmOpeningProfile_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtClrs()
        LoadCustCatg()
        Me.ControlBox = False
    End Sub
End Class