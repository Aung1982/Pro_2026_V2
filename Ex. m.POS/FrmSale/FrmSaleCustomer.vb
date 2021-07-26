Imports System.Data.SQLite
Public Class FrmSaleCustomer
    Private _toolTip As New ToolTip()
    Private Sub ToolTpLoad()
        _toolTip.Active = True
        _toolTip.AutoPopDelay = 5000
        _toolTip.IsBalloon = True
        _toolTip.InitialDelay = 100
        _toolTip.ToolTipIcon = ToolTipIcon.Info
        'Info1 = Info1 & "."
        _toolTip.SetToolTip(txtCash, "F1 (Sale Not Print),F2 (Sale and Print).")
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FrmAddCustomer.txtName.Enabled = True
        FrmAddCustomer.txtClrs()
        FrmAddCustomer.ShowDialog()

        AllLoadCust()
        'cboCust.DataSource = Cust_Table
        'cboCust.DisplayMember = "CName"
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address,OAmt,Balance From TblCProfile Order By AID DESC  LIMIT 1", con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            Dim GetDta As String = ds.Tables("E").Rows(0).Item("AID").ToString
            If GetDta <> "" Then
                cboCust.Text = ds.Tables("E").Rows(0).Item("CName").ToString
                txtPrvReamin.Text = ds.Tables("E").Rows(0).Item("Balance").ToString
                txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
                txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
                CID.Text = GetDta
            Else
                CustTxtClrs()
            End If
        Else
            CustTxtClrs()
        End If
    End Sub
    Private Sub cboCust_TextChanged(sender As Object, e As EventArgs) Handles cboCust.TextChanged
        ' 'TblCProfile AID, CName, PhNo, Address, OAmt, rKey
        Dim ds As New DataSet
        Dim da As SQLiteDataAdapter
        da = New SQLiteDataAdapter("Select AID,CName,PhNo,Address,OAmt,Balance From TblCProfile Where CName = '" & cboCust.Text & "' LIMIT 1", con_off)
        da.Fill(ds, "E")
        If ds.Tables("E").Rows.Count > 0 Then
            'Dim GetDta As String = ds.Tables("E").Rows(0).Item("AID").ToString
            '    Dim rows As DataRow() = Cust_Table.Select("CName = '" & cboCust.Text & "'")
            'If rows.Count > 0 Then
            txtAddress.Text = ds.Tables("E").Rows(0).Item("Address").ToString
            txtPhNo.Text = ds.Tables("E").Rows(0).Item("PhNo").ToString
            txtPrvReamin.Text = ds.Tables("E").Rows(0).Item("Balance").ToString
            CID.Text = ds.Tables("E").Rows(0).Item("AID").ToString
        Else
            CustTxtClrs()
        End If
    End Sub
    Private Sub CustTxtClrs()
        txtPrvReamin.Text = "0"
        txtAddress.Text = ""
        txtPhNo.Text = ""
        CID.Text = ""
    End Sub
    Private Sub CashLabelStd()
        Dim PrvAmt_ As Double = ChangeNumber(txtPrvReamin.Text)
        Dim NetTotal_ As Double = ChangeNumber(txtTotal.Text)
        Dim Cash_ As Double = ChangeNumber(txtCash.Text)
        'If PrvAmt_ < 0 Then
        '    lblPrvAmt.Text = "ယခင်ကြိုတင်ငွေ"
        'Else
        '    lblPrvAmt.Text = "ယခင်ကျန်ငွေ"
        'End If
        If CID.Text = "" Then
            lblCash.Text = "ပေးချေငွေ"
            lblRem.Text = "အမ်းငွေ"
            txtTotalRemain.Text = "0"
            txtPrvReamin.Text = "0"

            If Cash_ >= NetTotal_ Then
                txtRemain.Text = Cash_ - NetTotal_
            Else
                txtRemain.Text = 0
            End If
        Else
            If NetTotal_ > Cash_ Then
                lblCash.Text = "စရံငွေ"
                lblRem.Text = "ကျန်ငွေ"
                txtRemain.Text = NetTotal_ - Cash_
            Else
                lblCash.Text = "ပေးချေငွေ"
                lblRem.Text = "ကြိုတင်ငွေ"
                txtRemain.Text = Cash_ - NetTotal_
            End If
            If (PrvAmt_ + NetTotal_) > Cash_ Then
                txtTotalRemain.Text = (PrvAmt_ + NetTotal_) - Cash_
                lblTotalRemain.Text = "စုစုပေါင်းကျန်ငွေ"
            Else
                txtTotalRemain.Text = Cash_ - (PrvAmt_ + NetTotal_)
                lblTotalRemain.Text = "စုစုပေါင်းကြိုတင်ငွေ"
            End If
        End If
    End Sub
    Private Sub txtCash_TextChanged(sender As Object, e As EventArgs) Handles txtCash.TextChanged, txtDiscount.TextChanged, txtSubTotal.TextChanged 'txtTax.TextChanged,
        Dim Tax_ As Double = 0 ' ChangeNumber(txtTax.Text)
        Dim SubTotal_ As Double = ChangeNumber(txtSubTotal.Text)
        Dim Discount_ As Double = ChangeNumber(txtDiscount.Text)
        Dim Total As Double = SubTotal_ + Tax_ - Discount_
        txtTotal.Text = Total
        CashLabelStd()
    End Sub
    Private Sub CID_TextChanged(sender As Object, e As EventArgs) Handles CID.TextChanged
        CashLabelStd()
    End Sub
    Private Sub txtCash_KeyDown(sender As Object, e As KeyEventArgs) Handles txtCash.KeyDown
        Select Case e.KeyData
            Case Keys.F1
                If CID.Text = "" Then
                    MsgBox("Select ဖေါက်သည်။")
                    Exit Sub
                End If
                SaveToPurchase(False)
            Case Keys.F2
                If CID.Text = "" Then
                    MsgBox("Select ဖေါက်သည်။")
                    Exit Sub
                End If
                SaveToPurchase(True)
        End Select
    End Sub
    Private Sub SaveToPurchase(ByVal prt As Boolean)
        If UCSale.dt_Src.Rows.Count = 0 Then
            MsgBox("စာရင်းသွင်းရန် Data မရှိပါ")
            Exit Sub
        End If
        'Dim BStr As String = ""
        'Dim QStr As String = ""
        'Dim SStr As String = ""
        'For i As Integer = 0 To UCSale.dt_Src.Rows.Count - 1
        '    With UCSale.dt_Src.Rows(i)
        '        If i < UCSale.dt_Src.Rows.Count - 1 Then
        '            BStr = BStr & .Item("BCode").ToString & "|"
        '            QStr = QStr & .Item("Qty").ToString & "|"
        '            SStr = SStr & LoginStore & "|"
        '        Else
        '            BStr = BStr & .Item("BCode").ToString
        '            QStr = QStr & .Item("Qty").ToString
        '            SStr = SStr & LoginStore
        '        End If
        '    End With
        'Next
        'Dim Str As String = GetID_to_String("SELECT  dbo.chk_sale_qty4(N'" & BStr & "', '" & QStr & "', N'" & SStr & "','" & RegKey & "', '|') AS Result")
        'If Str <> "" Then
        '    MsgBox("အရေအတွက် မလုံလောက်ပါ ပစ္စည်းအမည်၊ " & Str)
        '    Exit Sub
        'End If

        Dim PayAmt_ As Double = ChangeNumber(txtCash.Text)
        Dim TotalAmt As Double = ChangeNumber(txtTotal.Text)
        Dim RemainAmt As Double = ChangeNumber(txtRemain.Text)
        Dim CrdCheck As Integer = ChangeNumber(CID.Text)
        Dim InAmt As Double = PayAmt_

        Dim S_Total As Double = ChangeNumber(txtSubTotal.Text)
        Dim D_Amt As Double = ChangeNumber(txtDiscount.Text)
        Dim T_Amt As Double = 0 'ChangeNumber(txtTax.Text)
        Dim Srv_Amt As Double = 0 'ChangeNumber(txtServices.Text)
        Dim Prv_Amt As Double = ChangeNumber(txtPrvReamin.Text)
        Dim TotalRemain As Double = ChangeNumber(txtTotalRemain.Text)
        Dim Lbl_P() As String
        ReDim Lbl_P(8)
        Lbl_P(0) = lblSubTotal.Text
        Lbl_P(1) = lblDisc.Text
        Lbl_P(2) = "" 'lblTax.Text
        Lbl_P(3) = "" ' lblServices.Text
        Lbl_P(4) = lblTotal.Text
        Lbl_P(5) = lblCash.Text
        Lbl_P(6) = lblRem.Text
        Lbl_P(7) = 0 'lblPrvAmt.Text
        Lbl_P(8) = lblTotalRemain.Text

        Dim Lbl_Dta() As String
        ReDim Lbl_Dta(8)
        Lbl_Dta(0) = Tp2(S_Total)
        Lbl_Dta(1) = Tp2(D_Amt)
        Lbl_Dta(2) = Tp2(T_Amt)
        Lbl_Dta(3) = Tp2(Srv_Amt)
        Lbl_Dta(4) = Tp2(TotalAmt)
        Lbl_Dta(5) = Tp2(PayAmt_)
        Lbl_Dta(6) = Tp2(RemainAmt)
        Lbl_Dta(7) = Tp2(Prv_Amt)
        Lbl_Dta(8) = Tp2(TotalRemain)

        Dim V_lbl() As String
        ReDim V_lbl(8)
        V_lbl(0) = cboCust.Text
        V_lbl(1) = txtAddress.Text 'Address
        V_lbl(2) = txtPhNo.Text 'Ph No.
        V_lbl(3) = "" ' UCSale.U.GetVrNo ' txtVNo.Text
        V_lbl(4) = txtDate.Text & ": " & TimeOfDay()
        V_lbl(5) = LoginUser ' UCSaleSetting.tx_Cashier.Text
        V_lbl(6) = "" 'Tp(ChangeNumber(txtTotalQty.Text))
        V_lbl(7) = "0"
        V_lbl(8) = ""
        UCSale.U.SaveSale(Lbl_P, Lbl_Dta, V_lbl, CrdCheck, InAmt, prt, x_CrPrintPreview, D_Amt)
        Me.Close()
    End Sub

    Private Sub FrmSaleCustomer_Load(sender As Object, e As EventArgs) Handles Me.Load
        ToolTpLoad()
        'txtVNo.Text = UCSale.U.GetVrNo()
    End Sub
End Class