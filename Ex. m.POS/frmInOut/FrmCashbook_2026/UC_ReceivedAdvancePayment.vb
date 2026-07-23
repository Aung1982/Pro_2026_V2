Imports System.Runtime.CompilerServices

Public Class UC_ReceivedAdvancePayment
    Private ReadOnly _cashInControls As New Dictionary(Of String, UserControl)
    Private ReadOnly _ucCustomerIn As New UC_CustomerIn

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

    Public Sub DoAction_Customer()
        If _ucCustomerIn Is Nothing Then
            MessageBox.Show("Customer အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucCustomerIn.DoAction()
    End Sub

    Private Sub UC_AccountReceivable_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadIni()
    End Sub

    Public Sub LoadIni()
        btnCustomer.BackColor = Color.FromArgb(26, 92, 107)
        btnCustomer.ForeColor = Color.White

        FrmCashIn._activeCashInCode = "CInSaYan"
        ShowCashInControl("Customer", Function() _ucCustomerIn)
        _ucCustomerIn.LoadIni()
    End Sub

End Class





