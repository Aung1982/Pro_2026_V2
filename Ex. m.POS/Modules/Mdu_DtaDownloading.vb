Imports System.ComponentModel
Imports System.Data.SqlClient
Imports System.Data.SQLite
Imports System.Text

Module Mdu_DtaDownloading
    Private WithEvents _myBackgroundWorker As BackgroundWorker
    'Public Up_Timer As Timer
    Public Sub InitializeBackgroundWorker()
        _myBackgroundWorker = New BackgroundWorker
        With _myBackgroundWorker
            '    .WorkerReportsProgress = True
            .WorkerSupportsCancellation = True
        End With
    End Sub
    Public Sub RunWorkerAsync() 'ByVal inputData As Integer)
        'FrmDeshboard.Start_Button.Enabled = False
        'Form2.Show()
        _myBackgroundWorker.RunWorkerAsync() 'inputData)
    End Sub
    Public Sub CancelWorker()
        _myBackgroundWorker.CancelAsync()
    End Sub
    Public Sub OnStartUploading()
        'FrmDeshboard.lblCloudtoSlite.Text = "downloading....."
        InitializeBackgroundWorker()
        _myBackgroundWorker.RunWorkerAsync()
        'Up_Timer.Start()
        'AddHandler Up_Timer.Tick, AddressOf Timer1_Tick
    End Sub
    Private Sub MyBackgroundWorker_DoWork(ByVal sender As Object, ByVal e As DoWorkEventArgs) Handles _myBackgroundWorker.DoWork
        Dim Qry_Stock As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getStock/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/ Where rKey = '" & RegKey & "'"
        FillCopy_SqLite_JsonAsp("TblStock", Qry_Stock)

        Dim Qry_PPrice As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getPPrice/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey
        FillCopy_SqLite_JsonAsp("TblPurchasePrice", Qry_PPrice)

        Dim Qry_Cust As String = "http://" & SrvIPAddress & ":8090/api/SpleshData/getCProfileV15/" & wSrvAddress & "/" & wSrvPassword & "/" & wDbName & "/" & RegKey & "/ Where rKey = '" & RegKey & "'"
        FillCopy_SqLite_JsonAsp("TblCProfile", Qry_Cust)
    End Sub
    Private Sub MyBackgroundWorker_RunWorkerCompleted(ByVal sender As Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles _myBackgroundWorker.RunWorkerCompleted

    End Sub

End Module
