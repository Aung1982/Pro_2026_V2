Public Class UCDeskboard_Owner
    Private _ucShop As UCShop

    Private Sub LoadShopLogin()
        If _ucShop IsNot Nothing Then
            Exit Sub
        End If

        _ucShop = New UCShop()

        _ucShop.Dock = DockStyle.Fill
        _ucShop.Margin = New Padding(0)

        AddHandler _ucShop.LoginSuccess, AddressOf ShopLoginSuccess
        pnlOwnerArea.Controls.Clear()
        pnlOwnerArea.Controls.Add(_ucShop)
        _ucShop.loadIni()
    End Sub
    Private Sub ShopLoginSuccess(storeName As String, cashAccount As String)
        'Dashboard Data ပြန် Load
        LoadDashboardData(storeName, cashAccount)
    End Sub
    Private Sub LoadDashboardData(storeName As String, cashAccount As String)
        'Summary
        'LoadTodaySales(storeName)

        ''KPI
        'LoadStockBalance(storeName)
        'LoadCashBalance(storeName, cashAccount)
        'LoadBankBalance(storeName)

        ''Payment
        'LoadPaymentBreakdown(storeName)

    End Sub
    Private Sub UCDeskboard_Owner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadShopLogin()
    End Sub


End Class
