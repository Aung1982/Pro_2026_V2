Imports System.Runtime.CompilerServices

Public Class UC_OtherPayable
        Private ReadOnly _cashInControls As New Dictionary(Of String, UserControl)
        Private ReadOnly _ucCustomerIn As New UC_CustomerIn
        Private ReadOnly _ucSupplierIn As New UC_SupplierIn
        Private ReadOnly _ucStaffIn As New UC_StaffIn
        Private ReadOnly _ucOtherIn As New UC_OtherIn
        'Dim UCCustomerIn As UC_CustomerIn = New UC_CustomerIn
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
                FrmCashIn._activeCashInCode = "CInPayYanShiNote"
                ShowCashInControl("Customer", Function() _ucCustomerIn)
                    _ucCustomerIn.LoadIni()

                Case "Supplier"
                FrmCashIn._activeCashInCode = "SOutPayYanShiNote"
                ShowCashInControl("Supplier", Function() _ucSupplierIn)
                    _ucSupplierIn.LoadIni()

                Case "ဝန်ထမ်း"
                FrmCashIn._activeCashInCode = "StaffInPayYanShiNote"
                ShowCashInControl("Staff", Function() _ucStaffIn)
                    _ucStaffIn.LoadIni()

                Case "Other"
                FrmCashIn._activeCashInCode = "OthInPayYanShiNote"
                ShowCashInControl("Other", Function() _ucOtherIn)
                    _ucOtherIn.LoadIni()
            End Select

        End Sub
        Public Sub DoAction_Customer()
            If _ucCustomerIn Is Nothing Then
                MessageBox.Show("Customer အရင်ရွေးပါ။")
                Exit Sub
            End If
            _ucCustomerIn.DoAction()
        End Sub
        Public Sub DoAction_Supplier()
            If _ucSupplierIn Is Nothing Then
                MessageBox.Show("Supplier အရင်ရွေးပါ။")
                Exit Sub
            End If
            _ucSupplierIn.DoAction()
        End Sub
        Public Sub DoAction_Staff()
            If _ucStaffIn Is Nothing Then
                MessageBox.Show("ဝန်ထမ်း အရင်ရွေးပါ။")
                Exit Sub
            End If
            _ucStaffIn.DoAction()
        End Sub
        Public Sub DoAction_Other()
            If _ucOtherIn Is Nothing Then
                MessageBox.Show("Other အရင်ရွေးပါ။")
                Exit Sub
            End If
            _ucOtherIn.DoAction()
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

            FrmCashIn._activeCashInCode = "CInSiteBack"
            ShowCashInControl("Customer", Function() _ucCustomerIn)
            _ucCustomerIn.LoadIni()
        End Sub
    End Class



