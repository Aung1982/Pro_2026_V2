
Imports System.Runtime.CompilerServices

    Public Class UC_FixedAssets
    Private ReadOnly _cashInControls As New Dictionary(Of String, UserControl)
    Private ReadOnly _ucFixedAssets_Buy As New UC_FixedAssets_Buy
    Private ReadOnly _ucFixedAssets_ConsignPaid As New UC_FixedAssets_ConsignPaid
    Private ReadOnly _ucFixedAssets_Sale As New UC_FixedAssets_Sale
    Private ReadOnly _ucFixedAssets_Stop As New UC_FixedAssets_Stop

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
            Case "ဝယ်"
                FrmCashOut._activeCashOutCode = "OutFxAsst"
                ShowCashInControl("ဝယ်", Function() _ucFixedAssets_Buy)
                _ucFixedAssets_Buy.LoadIni()

            Case "အရစ်ကျဆပ်"
                FrmCashOut._activeCashOutCode = "OutFxAsstConPaid"
                ShowCashInControl("အရစ်ကျဆပ်", Function() _ucFixedAssets_ConsignPaid)
                _ucFixedAssets_ConsignPaid.LoadIni()

            Case "ရောင်း"
                FrmCashOut._activeCashOutCode = "InFxAsstSale"
                ShowCashInControl("ရောင်း", Function() _ucFixedAssets_Sale)
                _ucFixedAssets_Sale.LoadIni()

            Case "ရပ်တန့်ရန်"
                FrmCashOut._activeCashOutCode = "InFxAsstStop"
                ShowCashInControl("ရပ်တန့်ရန်", Function() _ucFixedAssets_Stop)
                _ucFixedAssets_Stop.LoadIni()
        End Select

        End Sub
    Public Sub DoAction_Buy()
        If _ucFixedAssets_Buy Is Nothing Then
            MessageBox.Show("ဝယ်ကို အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucFixedAssets_Buy.DoAction()
    End Sub
    Public Sub DoAction_CongPaid()
        If _ucFixedAssets_ConsignPaid Is Nothing Then
            MessageBox.Show("အရစ်ကျဆပ် အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucFixedAssets_ConsignPaid.DoAction()
    End Sub
    Public Sub DoAction_Sale()
        If _ucFixedAssets_Sale Is Nothing Then
            MessageBox.Show("အရောင်းကို အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucFixedAssets_Sale.DoAction()
    End Sub
    Public Sub DoAction_Stop()
        If _ucFixedAssets_Stop Is Nothing Then
            MessageBox.Show("ရပ်တန့်ရန်ကို အရင်ရွေးပါ။")
            Exit Sub
        End If
        _ucFixedAssets_Stop.DoAction()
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

        FrmCashOut._activeCashOutCode = "OutFxAsst"
        ShowCashInControl("ဝယ်", Function() _ucFixedAssets_Buy)
        _ucFixedAssets_Buy.LoadIni()
    End Sub
    End Class
