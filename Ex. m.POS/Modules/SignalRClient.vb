Imports Microsoft.AspNetCore.SignalR.Client

Public Class SignalRClient
    Public HubConnection As HubConnection

    Public Async Function InitConnection(accountNo As String) As Task
        HubConnection = New HubConnectionBuilder().
            WithUrl("http://150.95.89.109:8090/chathub").Build()

        ' ReceiveMessage handler register
        HubConnection.On(Of String, String)("ReceiveMessage",
            Sub(senderAcc, query)
                MessageBox.Show("Query from " & senderAcc & vbCrLf & query)
                CreateTBL_Off(query)
            End Sub)

        Await HubConnection.StartAsync()
        ' Group join
        Await HubConnection.InvokeAsync("JoinGroup", accountNo)
    End Function
End Class
