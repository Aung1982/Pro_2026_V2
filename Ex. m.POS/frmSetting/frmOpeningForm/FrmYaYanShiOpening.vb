
Imports System.IO

Public Class FrmYaYanShiOpening
    Public ReadOnly _Controls As New Dictionary(Of String, UserControl)
    Private ReadOnly _ucCustomerOpening As New UCCustomerOpening
    Private ReadOnly _ucSupplierOpening As New UCSupplierOpening
    Private ReadOnly _ucOtherOpening As New UCOtherOpening
    Private Sub ShowCashInControl(key As String, createControl As Func(Of UserControl))
        Dim ctrl As UserControl = Nothing
        If Not _Controls.TryGetValue(key, ctrl) Then
            ctrl = createControl()
            ctrl.Dock = DockStyle.Fill
            _Controls.Add(key, ctrl)
        End If

        pnlContent.SuspendLayout()
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ctrl)
        ctrl.BringToFront()
        pnlContent.ResumeLayout()
        '_activeCashInCode = key
    End Sub

    Private Sub Shop_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click, btnSupplier.Click, btnStaff.Click, btnOther.Click, btnBank.Click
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
                ShowCashInControl("Customer", Function() _ucCustomerOpening)
                _ucCustomerOpening.isYaYanShi = False
                _ucCustomerOpening.LoadIni()

            Case "Supplier"
                ShowCashInControl("Supplier", Function() _ucSupplierOpening)
                _ucSupplierOpening.isYaYanShi = False
                _ucSupplierOpening.LoadIni()

            Case "ဝန်ထမ်း"
                ShowCashInControl("Staff", Function() _ucOtherOpening)
                _ucOtherOpening.TypeOfOther = "Staff"
                _ucOtherOpening.isYaYanShi = False
                _ucOtherOpening.LoadIni()

            Case "Other"
                ShowCashInControl("Other", Function() _ucOtherOpening)
                _ucOtherOpening.TypeOfOther = "Other"
                _ucOtherOpening.isYaYanShi = False
                _ucOtherOpening.LoadIni()

            Case "Bank"
                ShowCashInControl("Other", Function() _ucOtherOpening)
                _ucOtherOpening.TypeOfOther = "Bank"
                _ucOtherOpening.isYaYanShi = False
                _ucOtherOpening.LoadIni()
        End Select

    End Sub

    Private Sub FrmPayYanShiOpening_Load(sender As Object, e As EventArgs) Handles Me.Load
        ShowCashInControl("Customer", Function() _ucCustomerOpening)
        _ucCustomerOpening.isYaYanShi = False
        _ucCustomerOpening.LoadIni()
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White
    End Sub

    Private Sub LoadTextFiles()
        Dim fl As String = Application.StartupPath & "\Division.txt"
        If System.IO.File.Exists(fl) Then
            Dim lines As String() = File.ReadAllLines(fl)
            _ucCustomerOpening.cboDivision.Items.Clear()
            _ucCustomerOpening.cboDivision.Items.AddRange(lines)

            _ucSupplierOpening.cboDivision.Items.Clear()
            _ucSupplierOpening.cboDivision.Items.AddRange(lines)

            _ucOtherOpening.cboDivision.Items.Clear()
            _ucOtherOpening.cboDivision.Items.AddRange(lines)
        End If
    End Sub
End Class