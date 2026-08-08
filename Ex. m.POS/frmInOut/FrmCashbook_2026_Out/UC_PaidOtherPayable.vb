Imports System.Runtime.CompilerServices

Public Class UC_PaidOtherPayable
    Private ReadOnly _cashInControls As New Dictionary(Of String, UserControl)
    Private ReadOnly _ucCustomerOut As New UC_CustomerOut
    Private ReadOnly _ucSupplierOut As New UC_SupplierOut
    Private ReadOnly _ucStaffOut As New UC_StaffOut
    Private ReadOnly _ucOtherOut As New UC_OtherOut

    Private Function ShowCashInControl(key As String, createControl As Func(Of UserControl)) As UserControl
        Dim ctrl As UserControl = Nothing
        If Not _cashInControls.TryGetValue(key, ctrl) Then
            ctrl = createControl()
            ctrl.Dock = DockStyle.Fill
            ctrl.Margin = New Padding(0)
            _cashInControls.Add(key, ctrl)
        End If
        pnlContent.SuspendLayout()
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ctrl)
        ctrl.Visible = True
        ctrl.BringToFront()
        pnlContent.ResumeLayout()
        Return ctrl

    End Function
    Private Sub Shop_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click, btnSupplier.Click, btnStaff.Click, btnOther.Click
        'အားလုံးကို Normal ပြန်လုပ်
        For Each ctl As Control In pnlPeople.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White
                ctl.ForeColor = Color.Black
            End If
        Next
        'Click လုပ်ထားတာကို Selected
        Dim lbl As Label = CType(sender, Label)
        lbl.BackColor = Color.FromArgb(26, 92, 107)
        lbl.ForeColor = Color.White

        Select Case lbl.Text
            Case "Customer"
                FrmCashIn._activeCashInCode = "CInYaYanShiNote"
                ShowCashInControl("Customer", Function() _ucCustomerOut)
                _ucCustomerOut.LoadIni()

            Case "Supplier"
                FrmCashIn._activeCashInCode = "SOutPaidOtherPayable"
                ShowCashInControl("Supplier", Function() _ucSupplierOut)
                _ucSupplierOut.LoadIni()

            Case "ဝန်ထမ်း"
                FrmCashIn._activeCashInCode = "StfOutPaidOtherPayable"
                ShowCashInControl("Staff", Function() _ucStaffOut)
                _ucStaffOut.LoadIni()

            Case "Other"
                FrmCashIn._activeCashInCode = "OthOutPaidOtherPayable"
                ShowCashInControl("Other", Function() _ucOtherOut)
                _ucOtherOut.LoadIni()
        End Select

    End Sub
    Public Sub DoAction_Customer()
        If _ucCustomerOut Is Nothing Then
            MessageBox.Show("Customer အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucCustomerOut.DoAction()
    End Sub
    Public Sub DoAction_Supplier()
        If _ucSupplierOut Is Nothing Then
            MessageBox.Show("Supplier အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucSupplierOut.DoAction()
    End Sub
    Public Sub DoAction_Staff()
        If _ucStaffOut Is Nothing Then
            MessageBox.Show("ဝန်ထမ်း အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucStaffOut.DoAction()
    End Sub
    Public Sub DoAction_Other()
        If _ucOtherOut Is Nothing Then
            MessageBox.Show("Other အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucOtherOut.DoAction()
    End Sub
    Private Sub UC_AccountReceivable_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Public Sub LoadIni()
        For Each ctl As Control In pnlPeople.Controls
            If TypeOf ctl Is Label Then
                ctl.BackColor = Color.White
                ctl.ForeColor = Color.Black
            End If
        Next
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White

        FrmCashIn._activeCashInCode = "CInYaYanShiNote"
        ShowCashInControl("Customer", Function() _ucCustomerOut)
        _ucCustomerOut.LoadIni()
    End Sub
End Class
