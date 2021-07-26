Imports System.Data.SqlClient
Public Class UCSet_Adding
    Dim photobyte As Byte()
    Dim cmd As SqlCommand
    Private Sub UCSet_Adding_Leave(sender As Object, e As EventArgs) Handles Me.Leave
        UpdData()
    End Sub
    Private Sub UpdData()
        Dim itm2 As Integer = 0
        If ChkPacking.Checked = True Then itm2 = 1

        Dim M_ As String = ""
        M_ = M_ & "IF NOT EXISTS (SELECT Top(1) AID FROM TblAppSett"
        M_ = M_ & " WHERE  rKey= '" & RegKey & "') BEGIN INSERT INTO TblAppSett (IDate,Currency,NumSale,NoItmBCode,rKey)"
        M_ = M_ & " values ('" & LoginDate & "','" & cboCurrency.Text & "','" & cboSalePrice.SelectedIndex + 1 & "','" & itm2 & "','" & RegKey & "') End ELSE "
        'M_ = M_ & ",'" & ChkInSale.Checked & "','" & chkInCustomer.CheckState & "','" & chkInOther.CheckState & "','" & chkOutPurchase.CheckState & "','" & chkOutSupplier.CheckState & "','" & chkOutOther.CheckState & "','" & RegKey & "') End ELSE "

        M_ = M_ & "Update TblAppSett Set IDate = '" & LoginDate & "',Currency = '" & cboCurrency.Text & "',NumSale = '" & cboSalePrice.SelectedIndex + 1 & "',NoItmBCode = '" & itm2 & "' Where rKey = '" & RegKey & "';"
        'M_ = M_ & ",NoItmBCodePack = '0',InSale = '" & ChkInSale.CheckState & "',InCustomer = '" & chkInCustomer.CheckState & "',InOther = '" & chkInOther.CheckState & "'"
        'M_ = M_ & ",OutPurchase = '" & chkOutPurchase.CheckState & "',OutSupplier = '" & chkOutSupplier.CheckState & "',OutOther = '" & chkOutOther.CheckState & "' Where rKey = '" & RegKey & "';"
        If CreateTBL(M_) = True Then
            Std_Currency = cboCurrency.Text
            St_NumSalePrice = cboSalePrice.SelectedIndex + 1

            'St_itmBarcode = itm1
            'St_NoitmBarcode = itm2
            St_itmPackSize = itm2

            'St_InSale = ChkInSale.CheckState
            'St_InCustomer = chkInCustomer.CheckState
            'St_InOther = chkInOther.CheckState
            'St_OutPurchase = chkOutPurchase.CheckState
            'St_OutSupplier = chkOutSupplier.CheckState
            'St_OutOther = chkOutOther.CheckState
            'MsgBox("Save Complete!")
            'Me.Close()
        End If
    End Sub

    Private Sub UCSet_Adding_Load(sender As Object, e As EventArgs) Handles Me.Load

        'chkNoItmBCodeByPacking.Checked = St_itmPackSize

        'ChkInSale.CheckState = St_InSale
        'chkInCustomer.CheckState = St_InCustomer
        'chkInOther.CheckState = St_InOther
        'chkOutPurchase.CheckState = St_OutPurchase
        'chkOutSupplier.CheckState = St_OutSupplier
        'chkOutOther.CheckState = St_OutOther
    End Sub
    Public Sub LoadIni()
        Dim Path_ As String = Application.StartupPath & "\xData\xCurrency"
        cboCurrency.Items.Clear()
        cboCurrency.Items.Add("")
        Dim fileEntries As String() = IO.Directory.GetFiles(Path_, "*.png")
        Dim fileName As String
        For Each fileName In fileEntries
            If (System.IO.File.Exists(fileName)) Then
                Dim Of_ As String = fileName.Substring(Path_.Count + 1, 3)
                cboCurrency.Items.Add(Of_)
            End If
        Next

        cboCurrency.Text = Std_Currency
        cboSalePrice.SelectedIndex = St_NumSalePrice - 1

        'chkItmBCode.Checked = St_itmBarcode
        If St_itmPackSize = 1 Then
            ChkPacking.Checked = True
        Else
            ChkPacking.Checked = False
        End If
    End Sub

    Private Sub UCSet_Adding_ControlRemoved(sender As Object, e As ControlEventArgs) Handles Me.ControlRemoved
        UpdData()
    End Sub


End Class
