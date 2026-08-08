Imports System.Data.SQLite
Imports System.Management

Public Class FrmFindCredit
    Dim UC_DebitCredit As UCDebitCredit = New UCDebitCredit
    Private Sub reSetTypeClr()
        Dim dtName As String = ""
        For Each ctl As Control In pnlType.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White
                ctl.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub btnTypeCustomer_Click(sender As Object, e As EventArgs) Handles btnTypeCustomer.Click, btnTypeSupplier.Click, btnTypeOther.Click, btnTypeSupplier.Click,
             btnTypeSupplier.Click, btnTypeSupplier.Click, btnTypeSupplier.Click

        reSetTypeClr()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
        FindData()
    End Sub

    Private Sub reSetSelectClr()
        Dim dtName As String = ""
        For Each ctl As Control In pnlSelect.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White
                ctl.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click, btnSelectName.Click, btnSelectDueDate.Click,
        btnSelectInCredit.Click, btnSelectLevel.Click
        reSetSelectClr()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White
        FindData()
    End Sub


    Private Sub reSetDateClr()
        Dim dtName As String = ""
        For Each ctl As Control In pnlDate.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White
                ctl.ForeColor = Color.Black
            End If
        Next
    End Sub

    Private Sub btnDtToday_Click(sender As Object, e As EventArgs) Handles btnDtToday.Click, btnDtWeek.Click, btnDtMonth.Click, btnDtCustom.Click
        reSetDateClr()
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        If lbl.Text = "Custom" Then
            txtSDate.Enabled = True
            txtEDate.Enabled = True
        Else
            txtSDate.Enabled = False
            txtEDate.Enabled = False
        End If
    End Sub

    Private Sub FrmFindCredit_Load(sender As Object, e As EventArgs) Handles Me.Load
        reSetTypeClr()
        reSetSelectClr()
        reSetDateClr()

        btnTypeCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnTypeCustomer.ForeColor = Color.White

        btnSelectAll.BackColor = Color.FromArgb(26, 92, 107)
        btnSelectAll.ForeColor = Color.White

        btnDtToday.BackColor = Color.FromArgb(26, 92, 107)
        btnDtToday.ForeColor = Color.White

        txtSDate.Enabled = False
        txtEDate.Enabled = False

        If is_Consigment Then
            btnTypeConsign.Enabled = True
        Else
            btnTypeConsign.Enabled = False
        End If

        If is_Delivery Then
            btnTypeDeli.Enabled = True
        Else
            btnTypeDeli.Enabled = False
        End If
        cboSearch.DataSource = Nothing
    End Sub

    Private Function getType_() As String
        Dim TypeName As String = ""
        For Each ctl As Control In pnlType.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    TypeName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return TypeName
    End Function
    Private Function getSelect_() As String
        Dim TypeName As String = ""
        For Each ctl As Control In pnlSelect.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    TypeName = ctl.Text
                    Exit For
                End If
            End If
        Next
        Return TypeName
    End Function
    Private Function getDateString() As String
        Dim dtName As String = ""
        For Each ctl As Control In pnlDate.Controls
            If TypeOf ctl Is Label Then
                If ctl.BackColor = Color.FromArgb(26, 92, 107) Then
                    dtName = ctl.Text
                    Exit For
                End If
            End If
        Next
        If dtName = "" Then dtName = "Today"
        Return dtName
    End Function
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Sdt As String = ""
        Dim Edt As String = ""
        Select Case getDateString()
            Case "Today"
                Sdt = Today.ToString("yyyy-MM-dd")
                Edt = Today.ToString("yyyy-MM-dd")
            Case "This Week"
                Dim today As Date = Date.Today
                Dim dow As Integer = CInt(today.DayOfWeek)
                Dim offset As Integer = If(dow = 0, -6, (1 - dow))
                Dim startOfWeek As Date = today.AddDays(offset)
                Dim endOfWeek As Date = startOfWeek.AddDays(6)
                Dim firstDayOfMonth As Date = New Date(today.Year, today.Month, 1)
                Dim lastDayOfMonth As Date = firstDayOfMonth.AddMonths(1).AddDays(-1)
                If startOfWeek < firstDayOfMonth Then
                    startOfWeek = firstDayOfMonth
                End If
                If endOfWeek > lastDayOfMonth Then
                    endOfWeek = lastDayOfMonth
                End If
                Sdt = startOfWeek.ToString("yyyy-MM-dd")
                Edt = endOfWeek.ToString("yyyy-MM-dd")
            Case "This Month"
                Dim mth As Date = New Date(Today.Year, Today.Month, 1)
                Sdt = mth.ToString("yyyy-MM-dd")
                Edt = mth.AddMonths(1).AddDays(-1).ToString("yyyy-MM-dd")
            Case "Custom"
                Sdt = txtSDate.Value.ToString("yyyy-MM-dd")
                Edt = txtEDate.Value.ToString("yyyy-MM-dd")
        End Select
        Dim xAID As Integer = getcNameToAID()
        UC_DebitCredit.SelectType_ = getType_()
        Select Case getSelect_()
            Case "All"
                UC_DebitCredit.FindDataByAll("", 0)
            Case "အမည်"
                If xAID = 0 Then
                    MsgBox("Profile ရွေးချယ်ပါ။")
                    Exit Sub
                End If
                UC_DebitCredit.FindDataByName(Sdt, Edt, xAID, cboSearch.Text)
            Case "Due Date"
                If xAID = 0 Then
                    MsgBox("Profile ရွေးချယ်ပါ။")
                    Exit Sub
                End If
                UC_DebitCredit.FindDataByDueDate(Sdt, Edt, xAID, cboSearch.Text)
            Case "Point History"
                If xAID = 0 Then
                    MsgBox("Profile ရွေးချယ်ပါ။")
                    Exit Sub
                End If
                UC_DebitCredit.FindDataByPoint(xAID)
            Case "Level"
                If UC_DebitCredit.SelectType_ = "Customer" Or UC_DebitCredit.SelectType_ = "Supplier" Then
                    UC_DebitCredit.FindDataByAll(cboSearch.Text, 0)
                End If

            Case "အကြွေးကျန်"
                If UC_DebitCredit.SelectType_ = "Customer" Or UC_DebitCredit.SelectType_ = "Supplier" Then
                    UC_DebitCredit.FindDataByAll(cboSearch.Text, 1)
                End If
        End Select
        Me.Close()
    End Sub
    Private Function getcNameToAID() As Integer
        Dim rtn As Integer = 0
        Dim select_ As String = getSelect_()
        If select_ = "အမည်" Or select_ = "Due Date" Then
            Dim type_ As String = getType_()
            Dim qy As String = ""
            Select Case type_
                Case "Customer"
                    qy = "Select  AID   From TblCProfile Where CName = '" & cboSearch.Text & "'  LIMIT 1"
                Case "Supplier"
                    qy = "Select  AID From TblSProfile Where isConsign = 0  and CName = '" & cboSearch.Text & "' LIMIT 1"
                Case "Consigment"
                    qy = "Select  AID From TblSProfile Where isConsign = 1   and CName = '" & cboSearch.Text & "' LIMIT 1"
                Case "Other"
                    qy = "Select  AID From TblOProfile Where Type NOT IN ('Staff','Bank')  and CName = '" & cboSearch.Text & "' LIMIT 1"
                Case "ဝန်ထမ်း"
                    qy = "Select  AID From TblOProfile Where Type = 'Staff' and CName = '" & cboSearch.Text & "' LIMIT 1"
                Case "Bank"
                    qy = "Select  AID From TblOProfile Where Type = 'Bank'  and CName = '" & cboSearch.Text & "' LIMIT 1"
                Case "Delivery"
                    qy = "Select  AID From TblDProfile  Where CName = '" & cboSearch.Text & "' LIMIT 1"
            End Select
            If qy <> "" Then
                rtn = GetString_to_ID_off(qy)
            End If
        End If
        Return rtn
    End Function
    '====================================
    Private Sub FindData()
        cboSearch.DataSource = Nothing
        Dim select_ As String = getSelect_()
        If select_ = "အမည်" Or select_ = "Due Date" Then
            Dim type_ As String = getType_()
            Dim qy As String = ""
            Select Case type_
                Case "Customer"
                    qy = "Select  CName as Name_ From TblCProfile  order by CName"
                Case "Supplier"
                    If select_ = "အမည်" Then qy = "Select  SName as Name_ From TblSProfile Where isConsign = 0  order by SName"
                Case "Consigment"
                    If select_ = "အမည်" Then qy = "Select  SName as Name_ From TblSProfile Where isConsign = 1  order by SName"
                Case "Other"
                    If select_ = "အမည်" Then qy = "Select  CName as Name_ From TblOProfile Where Type NOT IN ('Staff','Bank') order by CName"
                Case "ဝန်ထမ်း"
                    '  Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  and Type = 'Staff' order by CName")
                    If select_ = "အမည်" Then qy = "Select  CName as Name_ From TblOProfile Where Type = 'Staff' order by CName"
                Case "Bank"
                    '    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by CName")
                    If select_ = "အမည်" Then qy = "Select  CName as Name_ From TblOProfile Where Type = 'Bank'  order by CName"
                Case "Delivery"
                    '("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
                    If select_ = "အမည်" Then qy = "Select  DName as Name_ From TblDProfile  order by DName"

            End Select
            If select_ = "Level" Then
                If type_ = "Customer" Then qy = "Select Category as Name_ From TblCusSupCatg Where Type = 'Cust'"
                If type_ = "Supplier" Then qy = "Select Category as Name_ From TblCusSupCatg Where Type = 'Sup'"
            End If

                If qy <> "" Then
                    Dim ds As New DataSet
                    ds = New DataSet()
                    Dim da As SQLiteDataAdapter
                    da = New SQLiteDataAdapter(qy, con_off)
                    da.Fill(ds, "A")
                    Dim R As DataRow = ds.Tables("A").NewRow
                    R("Name_") = ""
                    ds.Tables("A").Rows.InsertAt(R, 0)
                    cboSearch.DataSource = ds.Tables("A")
                    cboSearch.DisplayMember = "Name_"
                End If
            End If
    End Sub
End Class

'Private Sub txtSCAll_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtFind.TextChanged
'    If txtFind.Text = "" Then
'        pnlAllSC.Visible = False
'        Exit Sub
'    End If
'    If cboSearch.Text = "All" Then
'        pnlAllSC.Visible = False
'        Exit Sub
'    End If
'    pnlAllSC.Visible = True
'    Select Case cboType.Text
'        Case "Customer"
'            Select Case cboSearch.Text
'                Case "အမည်", "Due Date"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  order by CName")
'                Case "ဖုန်းနံပါတ်"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
'                Case "လိပ်စာ"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
'                Case "မြို့အမည်"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblCProfile Where UPPER(Town) like UPPER('%" & txtFind.Text & "%')  order by Town")
'            End Select
'        Case "Supplier", "Consignment"
'            Select Case cboSearch.Text
'                Case "အမည်"
'                    ' Dim sq As String = "Select  AID,SName,PhNo,Address From TblSProfile Where " & clm & " Like '" & v1 & "%' LIMIT 100"
'                    If cboType.Text = "Supplier" Then
'                        Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 0 LIMIT 100")
'                    Else
'                        Find_List_All("Select  AID,SName as CName,PhNo,Address From TblSProfile Where  SName Like '" & txtFind.Text & "%' AND isConsign = 1 LIMIT 100")
'                    End If

'                    'Case "ဖုန်းနံပါတ်"
'                    '    Find_List_Sup_All(txtFindBySelect.Text, "PhNo")
'                    'Case "လိပ်စာ"
'                    '    Find_List_Sup_All(txtFindBySelect.Text, "Address")
'                    'Case "မြို့အမည်"
'                    '    Find_List_Sup_All(txtFindBySelect.Text, "Town")
'            End Select
'        Case "Delivery"
'            'ဒီနေရာက စရန်
'            Select Case cboSearch.Text
'                Case "အမည်"
'                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(DName) like UPPER('%" & txtFind.Text & "%')  order by DName")
'                Case "ဖုန်းနံပါတ်"
'                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')  order by PhNo")
'                Case "လိပ်စာ"
'                    Find_List_All("Select  AID,DName as CName,PhNo,Address From TblDProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')  order by Address")
'            End Select
'        Case "ဝန်ထမ်း"
'            Select Case cboSearch.Text
'                Case "အမည်"
'                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')  and Type = 'Staff' order by CName")
'                Case "ဖုန်းနံပါတ်"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by PhNo")
'                Case "လိပ်စာ"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Staff'  order by Address")
'            End Select
'        Case "Other"
'            Select Case cboSearch.Text
'                Case "အမည်"
'                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')  order by CName")
'                Case "ဖုန်းနံပါတ်"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by PhNo")
'                Case "လိပ်စာ"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%') and Type NOT IN ('Staff','Bank')   order by Address")
'            End Select
'        Case "Bank"
'            Select Case cboSearch.Text
'                Case "အမည်"
'                    Find_List_All("Select  AID, CName,PhNo,Address From TblOProfile Where UPPER(CName) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by CName")
'                Case "ဖုန်းနံပါတ်"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(PhNo) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by PhNo")
'                Case "လိပ်စာ"
'                    Find_List_All("Select  AID,CName,PhNo,Address From TblOProfile Where UPPER(Address) like UPPER('%" & txtFind.Text & "%')   and Type = 'Bank'  order by Address")
'            End Select
'    End Select

'End Sub '
