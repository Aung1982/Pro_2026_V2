
Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmSaleByBank
    Dim UC_Sale As UCSale = New UCSale
    Public SaleDone As Boolean
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double
    Public BankName As String
    'Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
    '    calTotal()
    'End Sub
    Private Sub calTotal()
        Dim Tax As Double = ChangeNumber(txtTax.Text)
        'Dim SubTotal As Double = ChangeNumber(lblSubTotal.Text)
        Dim Discount As Double = ChangeNumber(txtDiscount.Text)

        If ChkDisPercent.Checked Then
            Dim DisRate As Double = Discount
            Discount = (UCSale.Sale_SubTotal_ * DisRate) / 100
        End If

        Dim Total As Double = (UCSale.Sale_SubTotal_ + Tax) - Discount
        Dim Cash As Double = ChangeNumber(txtCash.Text)
        txtTotal.Text = Tp(Total)
        'If Cash >= Total Then
        '    txtChange.Text = Tp(Cash - Total)
        'Else
        '    txtChange.Text = "0"
        'End If
    End Sub
    'Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
    '    Select Case e.KeyData
    '        Case Keys.Enter
    '            Paid()
    '    End Select
    'End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Paid()
    End Sub

    Private Sub FrmSaleVrChange_Load(sender As Object, e As EventArgs) Handles Me.Load
        SaleDone = False
        txtCclrs()
        UC_Sale.UsedPoint = 0
        UC_Sale.CustID = 0
        isDisKDownAmt = 0
        isDiscountKDownAmt = 0

        LoadCustCatg()
        txtCash.Focus()
        txtCash.SelectAll()
        txtDiscount.Text = Tp(UCSale.Sale_Dis_)
        txtTax.Text = Tp(UCSale.Sale_Tax_) 'FrmSaleDiscount.txtTax.Text
        'lblSubTotal.Text = Tp(UCSale.Sale_SubTotal_) ' FrmSaleDiscount.lblSubTotal.Text
        txtOrgDis.Text = Tp(UCSale.Sale_Dis_) ' txtDiscount.Text
        txtFOC.Text = Tp(UCSale.Sale_Foc_)
        txtTax.Text = Tp(UCSale.Sale_Tax_)
        txtTotal.Text = Tp(UCSale.Sale_NetTotal_)
        'txtChange.Text = "0"
        If is_TaxInclude And get_TaxPer > 0 Then
            lblTax.Text = "Tax (" & get_TaxPer & ") %"
            lblTax.Enabled = True
            txtTax.Enabled = True
        Else
            lblTax.Enabled = False
            txtTax.Enabled = False
        End If
        load_Staff()
        cboSeller.SelectedText = Selected_SalePerson
        'Me.ControlBox = False
        Dim rows = CashAccount_Table.Select("Account <> 'CASH'")
        Dim newDt As DataTable = CashAccount_Table.Clone()
        For Each r In rows
            newDt.ImportRow(r)
        Next
        cboBankAcc.DataSource = newDt
        cboBankAcc.DisplayMember = "Account"

        BankName = ""
    End Sub

    Private Sub SavedStaff()
        Dim stf_Name As String = UnUsedRemove(cboSeller.Text)
        Dim chk_ As String = GetID_to_String_off("SELECT Staff FROM TblStaff WHERE Staff = '" & stf_Name & "' LIMIT 1")
        If (chk_ = "") Then
            CreateTBL_Off("INSERT INTO TblStaff (Staff) values ('" + stf_Name + "')")
        End If
        Selected_SalePerson = stf_Name
    End Sub
    Private Sub load_Staff()
        Dim qry As String = "Select Staff From TblStaff"
        Dim dt As DataTable
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter(qry, con_off)
        da.Fill(ds, "E")
        dt = ds.Tables("E")
        Dim R As DataRow = dt.NewRow
        R("Staff") = ""
        dt.Rows.InsertAt(R, 0)
        cboSeller.DataSource = dt
        cboSeller.DisplayMember = "Staff"
    End Sub
    'Private Sub Button2_Click(sender As Object, e As EventArgs)
    '    SaleDone = False
    '    Me.Close()
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmAddCustomer.ShowDialog()
        LoadCustCatg()
    End Sub
    Private Sub txtCclrs()
        cboCustomer.SelectedIndex = 0
        lblCDetails.Text = ""
        If is_PointUsed = False Then
            txtPoint.Text = "Setting Off"
            lblPoint.Text = ""
        Else
            txtPoint.Text = "0"
            lblPoint.Text = ""
        End If
    End Sub

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select CName From TblCProfile", con_off)
        da.Fill(ds, "A")
        '"Select  AID,CName,PhNo,Address,Town,Division From TblCProfile "
        Dim R As DataRow = ds.Tables("A").NewRow
        R("CName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        cboCustomer.DataSource = ds.Tables("A")
        cboCustomer.DisplayMember = "CName"
    End Sub

    Private Sub cboCustomer_TextChanged(sender As Object, e As EventArgs) Handles cboCustomer.TextChanged
        If cboCustomer.Text <> "" Then
            If is_PointUsed = False Then
                cData_Offline()
            Else
                If Intr_Condi = True Then
                    cData_Online()
                Else
                    cData_Offline()
                End If
            End If
        Else
            lblCDetails.Text = ""
            If is_PointUsed = False Then
                txtPoint.Text = "Setting Off"
                txtPoint.ForeColor = Color.Red
                lblPoint.Text = ""
            Else
                txtPoint.ForeColor = Color.Black
                txtPoint.Text = "0"
                lblPoint.Text = ""
            End If
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub cData_Offline()
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblCProfile Where CName = '" & cboCustomer.Text & "'", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                UC_Sale.U.CustID = dt.Rows(0).Item("AID")
                txtPoint.Text = "Setting Off"
                lblPoint.Text = ""
                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                'Else
                '    With FrmNoData
                '        .data_ = "Invalid Customer!"
                '        .ShowDialog()
                '    End With
            End If
        Catch ex As Exception

            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub cData_Online()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cName") = cboCustomer.Text
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Sale/LoadCustomer_SaleCustomer_ByName", jsonToSend)
            Me.Cursor = Cursors.Arrow
            If api.Success Then
                dt = api.Table
            Else
                With FrmNoData
                    .data_ = "Error: " & api.Message & " (Code: " & api.ErrorCode & ")"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                UC_Sale.U.CustID = dt.Rows(0).Item("AID")
                Dim p As Double = dt.Rows(0).Item("PrvPoint")
                If is_PointUsed = False Then
                    txtPoint.Text = "Setting Off"
                    lblPoint.Text = ""
                Else
                    txtPoint.Text = "0"
                    lblPoint.Text = Tp(p)
                End If
                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                'Else
                '    With FrmNoData
                '        .data_ = "Invalid Customer!"
                '        .ShowDialog()
                '    End With
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
            'MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DisPKeyDown()
        Dim DisRate As Double = ChangeNumber(txtDiscount.Text)
        isDisKDownAmt = DisRate
        UCSale.DoDisEnter = True
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        calTotal()
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        UCSale.DoDisEnter = True
        DisRate = (100 * Discount_) / UCSale.Sale_SubTotal_
        For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
            With UCSale.dt_Src.Rows(i)
                If .Item("isFOC") = 0 Then .Item("Discount") = DisRate
            End With
        Next
        UC_Sale.AddingToDgv()
        calTotal()
    End Sub
    Private Sub txtDiscount_KeyDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                If ChkDisPercent.Checked Then
                    DisPKeyDown()
                Else
                    DisKeyDown()
                End If
                txtCash.Focus()
        End Select
    End Sub
    Private Sub txtDiscountLostFocus(sender As Object, e As EventArgs) Handles txtDiscount.LostFocus
        Dim dis As Double = ChangeNumber(txtDiscount.Text)
        Dim o_dis As Double = ChangeNumber(txtOrgDis.Text)
        If dis > 0 Then
            'DisKeyDown()
            If ChkDisPercent.Checked Then
                DisPKeyDown()
            Else
                DisKeyDown()
            End If
        End If
    End Sub

    'Bank Sale
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged
        txtBankAmt.Text = ChangeNumber(txtTotal.Text) - ChangeNumber(txtCash.Text)
        calTotal()
    End Sub
    'Private Sub doSale()
    '    Dim Cash As Double = ChangeNumber(txtCash.Text)
    '    Dim Total As Double = ChangeNumber(txtTotal.Text)
    '    If Cash >= Total Then
    '        If is_PointUsed = True And UC_Sale.CustID > 0 Then
    '            Dim rm As Double = ChangeNumber(lblPoint.Text)
    '            Dim uPoint As Double = ChangeNumber(txtPoint.Text)
    '            If (rm - uPoint) < 0 Then
    '                With FrmNoData
    '                    .data_ = "Point အရေအတွက် မှားနေပါသည်။"
    '                    .ShowDialog()
    '                End With
    '                Exit Sub
    '            End If
    '            UC_Sale.UsedPoint = ChangeNumber(txtPoint.Text)
    '        End If
    '        Selected_SalePerson = cboSeller.Text
    '        SaleDone = True
    '        Me.Close()
    '    Else
    '        MsgBox("Fill Amount")
    '        Exit Sub
    '    End If
    'End Sub

    Private Sub Paid()
        Dim CashAmt As Double = ChangeNumber(txtCash.Text)
        Dim BankAmt As Double = ChangeNumber(txtBankAmt.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        If (TotalAmt <> (CashAmt + BankAmt)) Then
            MsgBox("ကျသင့်ငွေနှင့် ပေးချေငွေမကိုက်ပါ။")
            Exit Sub
        End If
        If BankAmt > 0 Then
            If cboBankAcc.Text = "" Then
                MsgBox("ဘဏ်အမည် ထည့်ပါ။")
                Exit Sub
            End If
            If cboBankAcc.Text = "CASH" Then
                MsgBox("ဘဏ်အမည် ရွေးချယ်ပါ။")
                Exit Sub
            End If
        End If
        BankName = cboBankAcc.Text
        '==================
        Dim uPoint As Double = ChangeNumber(txtPoint.Text)
        If is_PointUsed = True And UC_Sale.CustID > 0 And uPoint > 0 Then
            Dim rm As Double = ChangeNumber(lblPoint.Text)
            If (rm - uPoint) < 0 Then
                With FrmNoData
                    .data_ = "Point အရေအတွက် မှားနေပါသည်။"
                    .ShowDialog()
                End With
                Exit Sub
            End If
            UC_Sale.UsedPoint = ChangeNumber(txtPoint.Text)
        End If
        SavedStaff()
        SaleDone = True
        Me.Close()
        '==================
        Me.Close()
    End Sub
End Class

