Public Class UC_AccountReceivable
    Private ReadOnly _cashInControls As New Dictionary(Of String, UserControl)

    Private ReadOnly _ucAccountReceivable_Customer As New UC_AccountReceivable_Customer
    Private ReadOnly _ucAccountReceivable_COD As New UC_AccountReceivable_COD
    Private Sub ShowCashInControl(key As String, createControl As Func(Of UserControl))
        Dim ctrl As UserControl = Nothing
        If Not _cashInControls.TryGetValue(key, ctrl) Then
            ctrl = createControl()
            ctrl.Dock = DockStyle.Fill
            _cashInControls.Add(key, ctrl)
        End If

        pnlContent.SuspendLayout()
        pnlContent.Controls.Clear()
        pnlContent.Controls.Add(ctrl)
        ctrl.BringToFront()
        pnlContent.ResumeLayout()
        '_activeCashInCode = key
    End Sub

    Private Sub Shop_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click, btnCod.Click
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
                FrmCashOut._activeCashOutCode = "CInByVou"
                ShowCashInControl("Customer", Function() _ucAccountReceivable_Customer)
                _ucAccountReceivable_Customer.LoadIni()
            Case "COD"
                FrmCashOut._activeCashOutCode = "CInCODYa"
                ShowCashInControl("COD", Function() _ucAccountReceivable_Customer)
                _ucAccountReceivable_Customer.LoadIni()
        End Select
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

        FrmCashOut._activeCashOutCode = "CInByVou"
        ShowCashInControl("Customer", Function() _ucAccountReceivable_Customer)
        _ucAccountReceivable_Customer.LoadIni()

    End Sub
End Class
