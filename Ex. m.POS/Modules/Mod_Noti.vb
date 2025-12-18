Imports System.Data.SQLite
Imports System.Text.RegularExpressions
Imports System.Windows.Input
Imports Microsoft.AspNetCore.SignalR.Client
Imports Newtonsoft.Json.Linq

Module Mod_Noti
    Public connNoti As HubConnection
    'Await InitSignalR()  
    Public Async Function InitSignalR() As Task
        connNoti = New HubConnectionBuilder().
            WithUrl("http://" & ApiUrl & "/chatHub?token=" & RegKey).
            WithAutomaticReconnect(New TimeSpan() {
                TimeSpan.FromSeconds(5),
                TimeSpan.FromSeconds(10),
                TimeSpan.FromSeconds(30),
                TimeSpan.FromSeconds(60)
            }).
            Build()

        ' 💡 Connection events
        AddHandler connNoti.Closed, AddressOf OnConnClosed
        AddHandler connNoti.Reconnecting, AddressOf OnReconnecting
        AddHandler connNoti.Reconnected, AddressOf OnReconnected

        ' 💡 Receive messages from server
        connNoti.On(Of String, String, String, String)("ReceiveMessage",
            Sub(RegKey_, LoginAc, message, title)
                ' Thread-safe UI update or global function call
                If title = "UserLogin" And RegKey = RegKey_ Then
                    RcvMsgAction(title, message)
                ElseIf (RegKey = RegKey_ AndAlso LoginAc <> RegAcNo) Then
                    RcvMsgAction(title, message)
                    'If message <> "" Then CreateTBL_OffNonRtn(message)
                    'MsgBox("📩 Message from " & LoginAc & "-> " & message)
                    'Show_Alert("📩 Message from " & LoginAc, message)
                End If
            End Sub)
        Await StartConn()
    End Function
    Public Sub RcvMsgAction(ByVal Title As String, ByVal msg As String)
        Select Case Title
            Case ""
                If msg <> "" Then CreateTBL_OffNonRtn(msg.Replace("«", ";")) 'Android တွင် သတိထားရန်  String[] queries = qry.split(";");
            '    For (String query : queries) {
            '    db.execSQL(query);
            '} 
            Case "Customer"
                Get_Customer()
            Case "Supplier"
                Get_SupplierCloudToOff()
            Case "Deli"
                Get_Deli()
            Case "DeliMen"
                Get_DeliMen()
            Case "Other"
                Get_OtherName()
            Case "StaffName"
                Get_StaffName()
            Case "Store"
                If msg <> "" Then
                    CreateTBL_OffNonRtn(msg.Replace("«", ";"))
                    AllStoreLoad()
                End If
            Case "Currency"
                Dim c() As String = GetData2valFromApi("http://" & ApiUrl & "/api/Shop/FrmDeshboardCurrency/" & DbName & "/" & RegKey)
                Currency_Rate = c(0)
                Currency_AID = c(1)
                UC_POut2.U.lblExRate.Text = CStr(Currency_Rate) & " Ks"
            Case "UserLogin"
                Dim Std As String = "" 'GetDataFromApi("http://" & ApiUrl & "/api/Global/ChkLoginUserStd/" & DbName & "/" & RegAcNo & "/" & RegKey)
                Dim jsonObject As New JObject()
                jsonObject("RegKey") = RegKey
                jsonObject("RegAcNo") = RegAcNo
                Dim jsonToSend As String = jsonObject.ToString()
                Dim api As ApiResult = PostJsonToApi_DT("Global/ChkLoginUserStd_2", jsonToSend)
                If api.Success Then
                    Std = api.val_1
                End If
                If GetLocalMachineId() <> Std Then
                    If Std <> "error" Then
                        MsgBox(RegAcNo & " သည် အခြား computer တွင်အသုံးပြုနေသည်။")
                        End
                    End If
                End If
            Case "SaleUnit"
                Get_CloudTblSaleUnit()
                'Dim d_ As Integer = GetString_to_ID_off("Select AID From TblStock Where sUName = '" & msg & "' LIMIT 1")
                'If d_ > 0 Then CreateTBL_Off("Delete From TblSaleUnit where AID = '" & d_ & "'")
            Case "PurchaseUnit"
                Get_CloudPUnit()
            Case "Services"
                Get_CloudTblServices()
        End Select
    End Sub
    Public Async Sub SendNoti(ByVal title As String, ByVal msg As String)
        If connNoti.State = HubConnectionState.Connected Then
            Await connNoti.InvokeCoreAsync("SendMessage", New Object() {RegKey, RegAcNo, msg, title})
        Else
            MsgBox("Not connected!")
        End If
    End Sub
    'If connNoti.State = HubConnectionState.Connected Then
    '            Await connNoti.InvokeCoreAsync("SendMessage", New Object() {rKey, RegNo, txtSend.Text})
    '        Else
    '            MsgBox("Not connected!")
    '        End If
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

        'Try
        '    If con_off.State = ConnectionState.Closed Then con_off.Open()
        '    Dim queries() As String = v1.Split("«"c)
        '    For Each query As String In queries
        '        Dim sql As String = query.Trim()
        '        If sql <> "" Then
        '            Using cmd As New SQLiteCommand(sql, con_off)
        '                cmd.ExecuteNonQuery()
        '            End Using
        '        End If
        '    Next
        '    Return True
        'Catch ex As Exception
        '    Return False
        'Finally
        '    If con_off.State = ConnectionState.Open Then con_off.Close()
        'End Try
    End Function

    Private Async Function StartConn() As Task
        Try
            Await connNoti.StartAsync()
            Await JoinChat()
            SetStatus("🟢 Connected", Color.LimeGreen)
        Catch ex As Exception
            SetStatus("🔴 Disconnected ❌ " & ex.Message, Color.Red)
        End Try
    End Function

    Private Async Function JoinChat() As Task
        'Try
        '    Dim userConnection As New UserConnection() With {
        '        .ConnectionID = connNoti.ConnectionId,
        '        .RegKey = rKey,
        '        .Store = RegNo,
        '        .UserName = Environment.MachineName
        '    }

        '    Await connNoti.InvokeCoreAsync("JoinChat", New Object() {userConnection})
        'Catch ex As Exception
        '    MsgBox("JoinChat error: " & ex.Message)
        'End Try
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
        SetStatus("🟢 Connected", Color.LimeGreen)
        Console.WriteLine("✅ Reconnected with ID: " & connectionId)
        Await JoinChat()
    End Function

    Private Async Function OnConnClosed(ex As Exception) As Task
        Console.WriteLine("❌ Connection closed, retrying in 3s...")
        SetStatus("🔴 Disconnected", Color.Red)
        Await Task.Delay(3000)
        Await StartConn()
    End Function

    Private Sub SetStatus(text As String, color As Color)
        If FrmDeshboard.lblStatus.InvokeRequired Then
            FrmDeshboard.lblStatus.Invoke(Sub()
                                              FrmDeshboard.lblStatus.Text = text
                                              FrmDeshboard.lblStatus.ForeColor = color
                                          End Sub)
        Else
            FrmDeshboard.lblStatus.Text = text
            FrmDeshboard.lblStatus.ForeColor = color
        End If
    End Sub
    Public Sub Show_Alert(ByVal title As String, ByVal message As String)
        Try
            Dim alert As New FrmAlert(title, message)
            alert.Show()
        Catch ex As Exception
            MsgBox("Alert error: " & ex.Message)
        End Try
    End Sub
End Module
