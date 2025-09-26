Imports Microsoft.AspNetCore.SignalR.Client



Public Class SignalRClient
    Public HubConnection As HubConnection
    Private _accountNo As String

    Public Async Function InitConnection(accountNo As String) As Task
        _accountNo = accountNo

        ' HubConnection with auto reconnect
        HubConnection = New HubConnectionBuilder().
            WithUrl("http://150.95.89.109:8090/chathub").
            WithAutomaticReconnect().
            Build()

        ' ReceiveMessage handler register
        HubConnection.On(Of String, String)("ReceiveMessage",
            Sub(senderAcc, query)
                If _accountNo = senderAcc Then
                    CreateTBL_Off(query)
                End If
            End Sub)

        ' Handle connection closed → try reconnect
        AddHandler HubConnection.Closed,
            Async Function(ex1 As Exception)
                Await Task.Delay(3000)
                Try
                    Await HubConnection.StartAsync()
                    ' rejoin group after reconnect
                    Await HubConnection.InvokeAsync("JoinGroup", _accountNo)
                Catch ex As Exception
                    MessageBox.Show("Reconnect failed: " & ex.Message)
                End Try
            End Function

        ' Handle reconnected event → ensure group join
        AddHandler HubConnection.Reconnected,
            Async Function(connectionId)
                Try
                    Await HubConnection.InvokeAsync("JoinGroup", _accountNo)
                Catch ex As Exception
                    MessageBox.Show("Rejoin group failed: " & ex.Message)
                End Try
            End Function

        ' Start connection
        Await HubConnection.StartAsync()
        ' First group join
        Await HubConnection.InvokeAsync("JoinGroup", accountNo)
    End Function
End Class

