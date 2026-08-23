Imports System.Data.SQLite
Imports System.Text.RegularExpressions
Imports System.Threading
Imports System.Windows.Input
Imports Microsoft.AspNetCore.SignalR.Client
Imports Newtonsoft.Json.Linq

Module Mod_Noti
    Public connNoti As HubConnection
    Private _frmDashboard As FrmDeshboard = Nothing

    Public Sub RegisterDashboard(frm As FrmDeshboard)
        _frmDashboard = frm
    End Sub

    Public Sub UnregisterDashboard(frm As FrmDeshboard)
        If Object.ReferenceEquals(_frmDashboard, frm) Then
            _frmDashboard = Nothing
        End If
    End Sub

    Public Sub SetStatus(text As String, color As Color)
        Dim frm As FrmDeshboard = _frmDashboard

        If frm Is Nothing Then Exit Sub
        If frm.IsDisposed Then Exit Sub
        If Not frm.IsHandleCreated Then Exit Sub
        If frm.InvokeRequired Then
            frm.BeginInvoke(
                New Action(
                    Sub()
                        If frm.IsDisposed Then Exit Sub
                        frm.lblStatus.Text = text
                        frm.lblStatus.ForeColor = color
                    End Sub
                )
            )
            Exit Sub
        End If
        frm.lblStatus.Text = text
        frm.lblStatus.ForeColor = color
    End Sub
    'Private Sub SetStatus(text As String, color As Color) ' Old Data
    '    If FrmDeshboard.lblStatus.InvokeRequired Then
    '        FrmDeshboard.lblStatus.Invoke(Sub()
    '                                          FrmDeshboard.lblStatus.Text = text
    '                                          FrmDeshboard.lblStatus.ForeColor = color
    '                                      End Sub)
    '    Else
    '        FrmDeshboard.lblStatus.Text = text
    '        FrmDeshboard.lblStatus.ForeColor = color
    '    End If
    'End Sub

    Public Async Function InitSignalR() As Task
        connNoti = New HubConnectionBuilder().
        WithUrl(HttpPrefix & "/chatHub?token=" & RegKey, Sub(opt)
                                                             opt.Transports =
            Microsoft.AspNetCore.Http.Connections.HttpTransportType.WebSockets Or
            Microsoft.AspNetCore.Http.Connections.HttpTransportType.LongPolling
                                                         End Sub).
        WithAutomaticReconnect(New TimeSpan() {
            TimeSpan.FromSeconds(5),
            TimeSpan.FromSeconds(10),
            TimeSpan.FromSeconds(30),
            TimeSpan.FromSeconds(60)
        }).
        Build()

        connNoti.ServerTimeout = TimeSpan.FromSeconds(30)
        connNoti.KeepAliveInterval = TimeSpan.FromSeconds(15)
        ' 💡 Connection events
        AddHandler connNoti.Closed, AddressOf OnConnClosed
        AddHandler connNoti.Reconnecting, AddressOf OnReconnecting
        AddHandler connNoti.Reconnected, AddressOf OnReconnected
        connNoti.On(Of String, String, String, String)("ReceiveMessage", Sub(RegKey_, LoginAc, message, title)
                                                                             If RegKey <> RegKey_ Then Return
                                                                             If title <> "UserLogin" AndAlso LoginAc = RegAcNo Then Return
                                                                             Task.Run(Async Function()
                                                                                          Try
                                                                                              Await RcvMsgAction(title, message)
                                                                                          Catch ex As Exception
                                                                                              LogError("ReceiveMessage", ex)
                                                                                          End Try
                                                                                      End Function)
                                                                         End Sub)
        Await StartConn()
    End Function
    Private ReadOnly _notiLock As New SemaphoreSlim(1, 1)
    Public Async Function RcvMsgAction(ByVal Title As String, ByVal msg As String) As Task
        Await _notiLock.WaitAsync()
        Try
            ' process one notification at a time
            Select Case Title
                Case ""
                    If msg <> "" Then
                        'Await Task.Run(Sub() CreateTBL_OffNonRtn(msg.Replace("«", ";"))
                        '    End Sub)
                        Await Task.Run(Sub()
                                           CreateTBL_OffNonRtn(msg.Replace("«", ";"))
                                       End Sub)
                    End If

                Case "Customer"
                    Await Task.Run(Sub()
                                       Get_Customer()
                                   End Sub)
                Case "Supplier"
                    Await Task.Run(Sub()
                                       Get_SupplierCloudToOff()
                                   End Sub)
                Case "Deli"
                    Await Task.Run(Sub()
                                       Get_Deli()
                                   End Sub)
                Case "DeliMen"
                    Await Task.Run(Sub()
                                       Get_DeliMen()
                                   End Sub)
                Case "Other"
                    Await Task.Run(Sub()
                                       Get_OtherName()
                                   End Sub)
                Case "StaffName"
                    Await Task.Run(Sub()
                                       Get_StaffName()
                                   End Sub)
                Case "Store"
                    If msg <> "" Then
                        CreateTBL_OffNonRtn(msg.Replace("«", ";"))
                        AllStoreLoad()
                    End If
                Case "Currency"
                    'Dim c() As String = GetData2valFromApi(HttpPrefix &  "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
                    'Currency_Rate = c(0)
                    'Currency_AID = c(1)
                    'FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
                    Dim c() As String = Await Task.Run(Function()
                                                           Return GetData2valFromApi(HttpPrefix & "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
                                                       End Function)

                    If FrmDeshboard.IsHandleCreated Then
                        FrmDeshboard.BeginInvoke(Sub()
                                                     Currency_Rate = c(0)
                                                     Currency_AID = c(1)
                                                     FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
                                                 End Sub)
                    End If

                Case "UserLogin"
                    Await Task.Run(Sub()
                                       Dim Std As String = "" 'GetDataFromApi(HttpPrefix &  "/api/Global/ChkLoginUserStd/" & DbName & "/" & RegAcNo & "/" & RegKey)
                                       Dim jsonObject As New JObject()
                                       jsonObject("RegKey") = RegKey
                                       jsonObject("RegAcNo") = RegAcNo
                                       Dim jsonToSend As String = jsonObject.ToString()
                                       Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Global/ChkLoginUserStd_2", jsonToSend)
                                       If api.Success Then
                                           Std = api.val_1
                                       End If
                                       If GetLocalMachineId() <> Std Then
                                           If Std <> "error" Then
                                               MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                                               End
                                           End If
                                       End If
                                   End Sub)
                Case "SaleUnit"
                    Await Task.Run(Sub()
                                       Get_CloudTblSaleUnit()
                                   End Sub)
                Case "UnitV2"
                    Await Get_CloudUnitConversionV2()

                Case "PurchaseUnit"
                    Await Task.Run(Sub()
                                       Get_CloudPUnit()
                                   End Sub)
                Case "Services"
                    Await Task.Run(Sub()
                                       Get_CloudTblServices2()
                                   End Sub)
                Case "ServicesNew"
                    Await Task.Run(Sub()
                                       Get_CloudTblServicesNewAll()
                                       Get_CloudTblServicesSub()
                                   End Sub)
                Case "ExpenseTitle"
                    Await Task.Run(Sub()
                                       getExpenseTitle()
                                       getExpenseSubTitle()
                                   End Sub)

            End Select
        Finally
            _notiLock.Release()
        End Try
    End Function
    Public Async Sub SendNoti(ByVal title As String, ByVal msg As String)
        Try
            If connNoti.State = HubConnectionState.Connected Then
                Await connNoti.InvokeCoreAsync("SendMessage", New Object() {RegKey, RegAcNo, msg, title})
                'Else
                '    MsgBox("Not connected!")
            End If
        Catch ex As Exception

        End Try

    End Sub
    Public Function CreateTBL_OffNonRtn(ByVal v1 As String) As Boolean
        Dim cmd As SQLiteCommand
        Try
            cmd = New SQLiteCommand(v1, con_off)
            If con_off.State = ConnectionState.Closed Then con_off.Open()
            cmd.ExecuteNonQuery()
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return True
        Catch ex As Exception
            MsgBox("SqLite Er. " & ex.Message)
            If con_off.State = ConnectionState.Open Then con_off.Close()
            Return False
        End Try
    End Function
    Private Async Function StartConn() As Task
        Try
            Await connNoti.StartAsync()
            Await JoinChat()
            SetStatus("Connected", Color.LimeGreen)
        Catch ex As Exception
            SetStatus("Disconnected ❌ " & ex.Message, Color.Red)
        End Try
    End Function
    Private Async Function JoinChat() As Task
        Try
            Dim userConnection As New UserConnection() With {.ConnectionID = connNoti.ConnectionId, .UserName = RegKey, .ShopName = RegAcNo}
            Await connNoti.InvokeCoreAsync("JoinChat", New Object() {userConnection})
        Catch ex As Exception
            MsgBox("JoinChat error: " & ex.Message)
        End Try
    End Function

    Private Async Function OnReconnecting(ex As Exception) As Task
        SetStatus("🟡 Reconnecting...", Color.Gold)
        Console.WriteLine("🔄 Reconnecting... " & If(ex?.Message, "no error"))
        Await Task.CompletedTask
    End Function

    Private Async Function OnReconnected(connectionId As String) As Task
        SetStatus("Connected", Color.LimeGreen)
        Console.WriteLine("✅ Reconnected with ID: " & connectionId)
        Await JoinChat()
    End Function

    'Private Async Function OnConnClosed(ex As Exception) As Task
    '    Console.WriteLine("❌ Connection closed, retrying in 3s...")
    '    SetStatus("🔴 Disconnected", Color.Red)
    '    Await Task.Delay(3000)
    '    Await StartConn()
    'End Function
    Private Function OnConnClosed(ex As Exception) As Task
        SetStatus("🔴 Disconnected", Color.Red)
        LogError("SignalR Closed", ex)
        Return Task.CompletedTask
    End Function
    Private Sub LogError(source As String, ex As Exception)
        Try
            Dim path = IO.Path.Combine(Application.StartupPath, "error.log")
            IO.File.AppendAllText(path,
            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{source}] {ex.Message}{Environment.NewLine}")
        Catch
        End Try
    End Sub


End Module

'Imports System.Data.SQLite
'Imports System.Text.RegularExpressions
'Imports System.Threading
'Imports System.Windows.Input
'Imports Microsoft.AspNetCore.SignalR.Client
'Imports Newtonsoft.Json.Linq

'Module Mod_Noti
'    Public connNoti As HubConnection
'    Private _frmDashboard As FrmDeshboard = Nothing

'    Public Sub RegisterDashboard(frm As FrmDeshboard)
'        _frmDashboard = frm
'    End Sub

'    Public Sub UnregisterDashboard(frm As FrmDeshboard)
'        If Object.ReferenceEquals(_frmDashboard, frm) Then
'            _frmDashboard = Nothing
'        End If
'    End Sub

'    Public Sub SetStatus(text As String, color As Color)
'        Dim frm As FrmDeshboard = _frmDashboard

'        If frm Is Nothing Then Exit Sub
'        If frm.IsDisposed Then Exit Sub
'        If Not frm.IsHandleCreated Then Exit Sub
'        If frm.InvokeRequired Then
'            frm.BeginInvoke(
'                New Action(
'                    Sub()
'                        If frm.IsDisposed Then Exit Sub
'                        frm.lblStatus.Text = text
'                        frm.lblStatus.ForeColor = color
'                    End Sub
'                )
'            )
'            Exit Sub
'        End If
'        frm.lblStatus.Text = text
'        frm.lblStatus.ForeColor = color
'    End Sub
'    'Private Sub SetStatus(text As String, color As Color) ' Old Data
'    '    If FrmDeshboard.lblStatus.InvokeRequired Then
'    '        FrmDeshboard.lblStatus.Invoke(Sub()
'    '                                          FrmDeshboard.lblStatus.Text = text
'    '                                          FrmDeshboard.lblStatus.ForeColor = color
'    '                                      End Sub)
'    '    Else
'    '        FrmDeshboard.lblStatus.Text = text
'    '        FrmDeshboard.lblStatus.ForeColor = color
'    '    End If
'    'End Sub

'    Public Async Function InitSignalR() As Task
'        connNoti = New HubConnectionBuilder().
'        WithUrl(HttpPrefix & "/chatHub?token=" & RegKey, Sub(opt)
'                                                             opt.Transports =
'            Microsoft.AspNetCore.Http.Connections.HttpTransportType.WebSockets Or
'            Microsoft.AspNetCore.Http.Connections.HttpTransportType.LongPolling
'                                                         End Sub).
'        WithAutomaticReconnect(New TimeSpan() {
'            TimeSpan.FromSeconds(5),
'            TimeSpan.FromSeconds(10),
'            TimeSpan.FromSeconds(30),
'            TimeSpan.FromSeconds(60)
'        }).
'        Build()

'        connNoti.ServerTimeout = TimeSpan.FromSeconds(30)
'        connNoti.KeepAliveInterval = TimeSpan.FromSeconds(15)
'        ' 💡 Connection events
'        AddHandler connNoti.Closed, AddressOf OnConnClosed
'        AddHandler connNoti.Reconnecting, AddressOf OnReconnecting
'        AddHandler connNoti.Reconnected, AddressOf OnReconnected
'        connNoti.On(Of String, String, String, String)("ReceiveMessage", Sub(RegKey_, LoginAc, message, title)
'                                                                             If RegKey <> RegKey_ Then Return
'                                                                             If title <> "UserLogin" AndAlso LoginAc = RegAcNo Then Return
'                                                                             Task.Run(Async Function()
'                                                                                          Try
'                                                                                              Await RcvMsgAction(title, message)
'                                                                                          Catch ex As Exception
'                                                                                              LogError("ReceiveMessage", ex)
'                                                                                          End Try
'                                                                                      End Function)
'                                                                         End Sub)
'        Await StartConn()
'    End Function
'    Private ReadOnly _notiLock As New SemaphoreSlim(1, 1)
'    Public Async Function RcvMsgAction(ByVal Title As String, ByVal msg As String) As Task
'        Await _notiLock.WaitAsync()
'        Try
'            ' process one notification at a time
'            Select Case Title
'                Case ""
'                    If msg <> "" Then
'                        'Await Task.Run(Sub() CreateTBL_OffNonRtn(msg.Replace("«", ";"))
'                        '    End Sub)
'                        Await Task.Run(Sub()
'                                           CreateTBL_OffNonRtn(msg.Replace("«", ";"))
'                                       End Sub)
'                    End If

'                Case "Customer"
'                    Await Task.Run(Sub()
'                                       Get_Customer()
'                                   End Sub)
'                Case "Supplier"
'                    Await Task.Run(Sub()
'                                       Get_SupplierCloudToOff()
'                                   End Sub)
'                Case "Deli"
'                    Await Task.Run(Sub()
'                                       Get_Deli()
'                                   End Sub)
'                Case "DeliMen"
'                    Await Task.Run(Sub()
'                                       Get_DeliMen()
'                                   End Sub)
'                Case "Other"
'                    Await Task.Run(Sub()
'                                       Get_OtherName()
'                                   End Sub)
'                Case "StaffName"
'                    Await Task.Run(Sub()
'                                       Get_StaffName()
'                                   End Sub)
'                Case "Store"
'                    If msg <> "" Then
'                        CreateTBL_OffNonRtn(msg.Replace("«", ";"))
'                        AllStoreLoad()
'                    End If
'                Case "Currency"
'                    'Dim c() As String = GetData2valFromApi(HttpPrefix &  "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
'                    'Currency_Rate = c(0)
'                    'Currency_AID = c(1)
'                    'FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
'                    Dim c() As String = Await Task.Run(Function()
'                                                           Return GetData2valFromApi(HttpPrefix & "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
'                                                       End Function)

'                    If FrmDeshboard.IsHandleCreated Then
'                        FrmDeshboard.BeginInvoke(Sub()
'                                                     Currency_Rate = c(0)
'                                                     Currency_AID = c(1)
'                                                     FrmDeshboard.lblExRate.Text = CStr(Currency_Rate) & " Ks"
'                                                 End Sub)
'                    End If

'                Case "UserLogin"
'                    Await Task.Run(Sub()
'                                       Dim Std As String = "" 'GetDataFromApi(HttpPrefix &  "/api/Global/ChkLoginUserStd/" & DbName & "/" & RegAcNo & "/" & RegKey)
'                                       Dim jsonObject As New JObject()
'                                       jsonObject("RegKey") = RegKey
'                                       jsonObject("RegAcNo") = RegAcNo
'                                       Dim jsonToSend As String = jsonObject.ToString()
'                                       Dim api As ApiResult = PostJsonToApi_DT_No_Anyc("Global/ChkLoginUserStd_2", jsonToSend)
'                                       If api.Success Then
'                                           Std = api.val_1
'                                       End If
'                                       If GetLocalMachineId() <> Std Then
'                                           If Std <> "error" Then
'                                               MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
'                                               End
'                                           End If
'                                       End If
'                                   End Sub)
'                Case "SaleUnit"
'                    Await Task.Run(Sub()
'                                       Get_CloudTblSaleUnit()
'                                   End Sub)

'                Case "PurchaseUnit"
'                    Await Task.Run(Sub()
'                                       Get_CloudPUnit()
'                                   End Sub)
'                Case "Services"
'                    Await Task.Run(Sub()
'                                       Get_CloudTblServices2()
'                                   End Sub)
'                Case "ServicesNew"
'                    Await Task.Run(Sub()
'                                       Get_CloudTblServicesNewAll()
'                                       Get_CloudTblServicesSub()
'                                   End Sub)
'                Case "ExpenseTitle"
'                    Await Task.Run(Sub()
'                                       getExpenseTitle()
'                                       getExpenseSubTitle()
'                                   End Sub)

'            End Select
'        Finally
'            _notiLock.Release()
'        End Try
'    End Function
'    Public Async Sub SendNoti(ByVal title As String, ByVal msg As String)
'        Try
'            If connNoti.State = HubConnectionState.Connected Then
'                Await connNoti.InvokeCoreAsync("SendMessage", New Object() {RegKey, RegAcNo, msg, title})
'                'Else
'                '    MsgBox("Not connected!")
'            End If
'        Catch ex As Exception

'        End Try

'    End Sub
'    Public Function CreateTBL_OffNonRtn(ByVal v1 As String) As Boolean
'        Dim cmd As SQLiteCommand
'        Try
'            cmd = New SQLiteCommand(v1, con_off)
'            If con_off.State = ConnectionState.Closed Then con_off.Open()
'            cmd.ExecuteNonQuery()
'            If con_off.State = ConnectionState.Open Then con_off.Close()
'            Return True
'        Catch ex As Exception
'            MsgBox("SqLite Er. " & ex.Message)
'            If con_off.State = ConnectionState.Open Then con_off.Close()
'            Return False
'        End Try
'    End Function
'    Private Async Function StartConn() As Task
'        Try
'            Await connNoti.StartAsync()
'            Await JoinChat()
'            SetStatus("Connected", Color.LimeGreen)
'        Catch ex As Exception
'            SetStatus("Disconnected ❌ " & ex.Message, Color.Red)
'        End Try
'    End Function
'    Private Async Function JoinChat() As Task
'        Try
'            Dim userConnection As New UserConnection() With {.ConnectionID = connNoti.ConnectionId, .UserName = RegKey, .ShopName = RegAcNo}
'            Await connNoti.InvokeCoreAsync("JoinChat", New Object() {userConnection})
'        Catch ex As Exception
'            MsgBox("JoinChat error: " & ex.Message)
'        End Try
'    End Function

'    Private Async Function OnReconnecting(ex As Exception) As Task
'        SetStatus("🟡 Reconnecting...", Color.Gold)
'        Console.WriteLine("🔄 Reconnecting... " & If(ex?.Message, "no error"))
'        Await Task.CompletedTask
'    End Function

'    Private Async Function OnReconnected(connectionId As String) As Task
'        SetStatus("Connected", Color.LimeGreen)
'        Console.WriteLine("✅ Reconnected with ID: " & connectionId)
'        Await JoinChat()
'    End Function

'    'Private Async Function OnConnClosed(ex As Exception) As Task
'    '    Console.WriteLine("❌ Connection closed, retrying in 3s...")
'    '    SetStatus("🔴 Disconnected", Color.Red)
'    '    Await Task.Delay(3000)
'    '    Await StartConn()
'    'End Function
'    Private Function OnConnClosed(ex As Exception) As Task
'        SetStatus("🔴 Disconnected", Color.Red)
'        LogError("SignalR Closed", ex)
'        Return Task.CompletedTask
'    End Function
'    Private Sub LogError(source As String, ex As Exception)
'        Try
'            Dim path = IO.Path.Combine(Application.StartupPath, "error.log")
'            IO.File.AppendAllText(path,
'            $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{source}] {ex.Message}{Environment.NewLine}")
'        Catch
'        End Try
'    End Sub


'End Module
