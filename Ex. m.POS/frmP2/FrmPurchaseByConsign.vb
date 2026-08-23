Imports System.Data.SQLite
Imports Newtonsoft.Json.Linq

Public Class FrmPurchaseByConsign
    Private _toolTip As New ToolTip()
    Dim UC_Purchase As UCPurchase = New UCPurchase
    Dim UCPOut2 As UC_POut2 = New UC_POut2
    Private isDisKDownAmt As Double
    Private isDiscountKDownAmt As Double

    Dim town_ As String
    Dim dividion_ As String
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        '_toolTip.SetToolTip(txtCash, "F1 (Purchase Not Print),F2 (Purchase and Print),")
        _toolTip.SetToolTip(txtSCName, "ENTER (Set Supplier).")
    End Sub

    Private Sub LoadCustCatg()
        Dim ds As New DataSet
        ds = New DataSet()
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select SName From TblSProfile Where isConsign =1", con_off)
        da.Fill(ds, "A")
        Dim R As DataRow = ds.Tables("A").NewRow
        R("SName") = ""
        ds.Tables("A").Rows.InsertAt(R, 0)
        txtSCName.DataSource = ds.Tables("A")
        txtSCName.DisplayMember = "SName"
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
    Private Sub FrmPurchaseSupplier_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadCustCatg()
        load_Staff()

        isDisKDownAmt = 0
        isDiscountKDownAmt = 0
        ToolTpLoad()
        'txtCash.Text = ""
        town_ = ""
        dividion_ = ""
        txtSCName.Text = ""

    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Cash(chkPrint.Checked)
    End Sub
    Private Sub Cash(ByVal prt_ As Boolean)
        If UC_Purchase.U.ConsigID < 1 Or UC_Purchase.U.ConsigID = 0 Then
            MsgBox("Select Supplier!")
            Exit Sub
        End If
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        'Dim Dp_Amt As Double = ChangeNumber(txtDisP.Text)
        If D_Amt <> isDiscountKDownAmt Then ' Or Dp_Amt <> isDisKDownAmt Then
            'If D_Amt > 0 Then
            DisKeyDown()
            'Else
            '    DisPKeyDown()
            'End If
        End If

        Dim Cash_ As Double = 0 ' ChangeNumber(txtCash.Text)
        Dim Bank_Amt As Double = 0
        Dim Cash_Amt As Double = Cash_
        Calculate()
        Dim PayAmt_ As Double = 0 ' ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim InAmt As Double = PayAmt_
        Dim PCur As Boolean = UC_Purchase.Chk_PurByCury.Checked
        Dim S_Total As Double = UC_Purchase.Purchase_SubTotal_ ' ChangeNumber(txtSubTotal.Text)

        Dim foc_ As Double = UC_Purchase.Purchase_FOC_ ' ChangeNumber(txtFOC.Text)
        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)

        SavedStaff()
        Dim Lbl_P() As String
        ReDim Lbl_P(9)
        Lbl_P(0) = Vr_Footer_SubTotal
        Lbl_P(1) = Vr_Footer_Dis
        Lbl_P(2) = Vr_Footer_FOC
        Lbl_P(3) = ""
        Lbl_P(4) = Vr_Footer_Total
        Lbl_P(5) = Vr_Footer_Ca_Cash
        Lbl_P(6) = Vr_Footer_Crd_Rem ' lbl_Rem.Text & " "
        Lbl_P(7) = "" ' "ယခင်ကျန်ငွေ" & " "
        Lbl_P(8) = "" ' lbl_TotalRem.Text & " "
        Lbl_P(9) = ""

        VouFooterList = New List(Of Tuple(Of String, String, Boolean))()
        VouFooterList.Add(Tuple.Create(Vr_Footer_SubTotal, Tpc(S_Total), False))
        If Tp(D_Amt) <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_Dis, Tp(D_Amt), False))
        If foc_ <> "0" Then VouFooterList.Add(Tuple.Create(Vr_Footer_FOC, Tp(foc_), False))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Total, Tp(TotalAmt), True))
        VouFooterList.Add(Tuple.Create(Vr_Footer_Ca_Cash, Tp(PayAmt_), False))
        'VouFooterList.Add(Tuple.Create(Vr_Footer_Crd_Rem, Tp(RemainAmt), False))

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(9)
        Lbl_Dta(0) = Tpc(S_Total)
        Lbl_Dta(1) = Tpc(D_Amt)
        Lbl_Dta(2) = Tpc(foc_)
        Lbl_Dta(3) = Tpc(Srv_Amt)
        Lbl_Dta(4) = Tpc(TotalAmt)
        Lbl_Dta(5) = Tpc(PayAmt_)
        Lbl_Dta(6) = "0"
        Lbl_Dta(7) = "0"

        'If chkPrvAmt.Checked = True Then
        '    Lbl_Dta(7) = Tpc(Prv_Amt) & " Ks"
        '    VouFooterList.Add(Tuple.Create("ယခင်ကျန်ငွေ" & " ", Tpc(Prv_Amt) & " Ks", False))
        'Else
        '    Lbl_Dta(7) = "0"
        'End If
        'VouFooterList.Add(Tuple.Create(lbl_TotalRem.Text & " ", Tp(TotalRemain), False))
        Lbl_Dta(8) = "0" ' Tpc(TotalRemain)
        Lbl_Dta(9) = "0"

        Dim V_lbl() As String
        ReDim V_lbl(11)
        V_lbl(0) = txtSCName.Text 'CName
        V_lbl(1) = txtAddress.Text
        V_lbl(2) = txtPhNo.Text
        V_lbl(3) = ""
        V_lbl(4) = LoginDate & ": " & TimeOfDay()
        V_lbl(5) = Selected_SalePerson 'LoginUser
        V_lbl(6) = "Purchase"
        V_lbl(7) = ""
        V_lbl(8) = ""
        V_lbl(9) = town_
        V_lbl(10) = dividion_

        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim NetCrdPurAmt As Double = (S_Total - Discount_)

        'If UC_POut2.Chk_Consig.Checked = True And is_Consigment = True Then
        '    If isCreditPurchase = 0 And ConsigID = 1 Then
        '        isConsign = 1
        '    Else
        '        MsgBox("Consigment Supplier ရွေးချယ်ပါ။")
        '        'OpenSupplier() frmPurchaseByConsign.ShowDiaglog
        '        Exit Sub
        '    End If
        'End If
        UC_Purchase.U.SaveToPurchase(0, "CASH", prt_, Lbl_P, Lbl_Dta, V_lbl, 0, 0, True, 0, 1)
        'UC_Purchase.U.SaveToPurchase(0, "CASH", prt_, Lbl_P, Lbl_Dta, V_lbl, Cash_Amt, Bank_Amt, True, NetCrdPurAmt, 1)
        Me.Close()
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs)  ', txtDiscount.TextChanged
        Calculate()
    End Sub

    Private Sub txtDiscount_MouseDown(sender As Object, e As KeyEventArgs) Handles txtDiscount.KeyDown
        Select Case e.KeyData
            Case Keys.Enter
                DisKeyDown()
        End Select
    End Sub
    Private Sub DisKeyDown()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        'Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        isDiscountKDownAmt = Discount_
        Dim DisRate As Double = 0
        DisRate = (100 * Discount_) / UC_Purchase.Purchase_SubTotal_
        For i As Integer = 0 To UC_Purchase.dt_Src.Rows.Count - 1
            With UC_Purchase.dt_Src.Rows(i)
                If .Item("isFOC") = 1 Then
                    Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
                    .Item("BDis") = d_s
                    .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
                    .Item("BDisPer") = d_s * (.Item("Qty"))
                End If
            End With
        Next
        UC_Purchase.AddingToDgv()
        Calculate()
    End Sub

    Private Sub txtDiscount_Leave(sender As Object, e As EventArgs) Handles txtDiscount.Leave
        DisKeyDown()
    End Sub
    'Private Sub DisPKeyDown()
    '    'Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
    '    Dim DisRate As Double = ChangeNumber(txtDisP.Text)
    '    isDisKDownAmt = DisRate
    '    For i As Integer = 0 To UC_Purchase.dt_Src.Rows.Count - 1
    '        With UC_Purchase.dt_Src.Rows(i)
    '            If .Item("isFOC") = 1 Then
    '                Dim d_s As Double = (.Item("BPrice") * DisRate) / 100
    '                .Item("BDis") = d_s
    '                .Item("Total") = (.Item("BPrice") - d_s) * (.Item("Qty"))
    '                .Item("BDisPer") = d_s * (.Item("Qty"))
    '            End If
    '        End With
    '    Next
    '    UC_Purchase.AddingToDgv()
    '    Calculate()
    'End Sub
    Private Sub Calculate()
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = UC_Purchase.Purchase_SubTotal_ - Discount_
        UC_Purchase.lbl_Total.Text = Tp(Total)
        'txtCash.Text = Tp(Total)
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        frmSupplierSub.ShowDialog()
        LoadCustCatg()
    End Sub

    Private Sub txtSCName_TextChanged(sender As Object, e As EventArgs) Handles txtSCName.TextChanged
        If txtSCName.Text <> "" Then
            If Intr_Condi = True Then
                cData_Online()
            Else
                cData_Offline()
            End If
        Else
            txtCutClrs()
            lblCDetails.Text = ""
        End If
        Me.Cursor = Cursors.Arrow
    End Sub

    Private Sub cData_Offline()
        Try
            Dim dt As DataTable
            Dim ds As New DataSet
            ds = New DataSet()
            Dim da As SQLiteDataAdapter
            da = New SQLiteDataAdapter("Select * From TblSProfile Where SName = '" & txtSCName.Text & "'", con_off)
            da.Fill(ds, "A")
            dt = ds.Tables("A")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                UC_Purchase.U.ConsigID = dt.Rows(0).Item("AID")
                UC_Purchase.U.CustName = dt.Rows(0).Item("SName").ToString
                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
                'CashLabelStd_off()
            End If
        Catch ex As Exception
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
        End Try
    End Sub
    Private Sub txtCutClrs()
        UC_Purchase.U.ConsigID = 0
        UC_Purchase.U.CustName = ""
        town_ = ""
        dividion_ = ""
        txtAddress.Text = ""
        txtPhNo.Text = ""
    End Sub
    Private Sub cData_Online()
        Try
            Dim jsonObject As New JObject()
            jsonObject("RegKey") = RegKey
            jsonObject("cName") = txtSCName.Text
            jsonObject("isConsign") = "1"
            Dim jsonToSend As String = jsonObject.ToString()
            Dim dt As DataTable
            Me.Cursor = Cursors.WaitCursor
            Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Purchase/LoadSupplier_PurchaseCustomer_ByName", jsonToSend)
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
                UC_Purchase.U.ConsigID = dt.Rows(0).Item("AID")
                UC_Purchase.U.CustName = dt.Rows(0).Item("SName").ToString
                lblCDetails.Text = dt.Rows(0).Item("Category").ToString & " " & dt.Rows(0).Item("PhNo").ToString & " " & dt.Rows(0).Item("Town").ToString
                txtAddress.Text = dt.Rows(0).Item("Address").ToString
                txtPhNo.Text = dt.Rows(0).Item("PhNo").ToString
                town_ = dt.Rows(0).Item("Town").ToString
                dividion_ = dt.Rows(0).Item("Division").ToString
                Calculate()
            End If
        Catch ex As Exception
            Me.Cursor = Cursors.Arrow
            With FrmNoData
                .data_ = ex.Message
                .ShowDialog()
            End With
            Exit Sub
        End Try
    End Sub
End Class

