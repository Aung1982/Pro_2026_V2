Public Class frmCalculatePLAndBS
    Private ReadOnly _ucReportAccount As UCReportAccount
    Public Sub New(parentUC As UCReportAccount)
        InitializeComponent()
        _ucReportAccount = parentUC
    End Sub
    Private Sub frmCalculatePLAndBS_Load(sender As Object, e As EventArgs) Handles Me.Load
        CboStore.DataSource = Store_Table
        CboStore.DisplayMember = "Store"
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        _ucReportAccount.CalProfAndBS(CboStore.Text)
        Me.Close()
    End Sub
End Class