Imports Microsoft.AspNetCore.SignalR.Client

Public Class SignalRClient
    Private connection As HubConnection

    ' Connect to the Hub
    Public Async Function StartAsync() As Task
        Try
            connection = New HubConnectionBuilder() _
                .WithUrl("http://150.95.89.109:8090/chathub") _
                .Build()

            connection.On(Of String, String)("ReceiveMessage", Sub(rkey, message)
                                                                   Console.WriteLine($"Received from {rkey}: {message}")
                                                                   ' Raise event for UI
                                                                   RaiseEvent MessageReceived(rkey, message)
                                                               End Sub)

            Await connection.StartAsync()
            Console.WriteLine("Connected to SignalR Hub")
            RaiseEvent Connected()
        Catch ex As Exception
            MessageBox.Show("SignalR Connect Error: " & ex.Message)
        End Try
    End Function

    ' Join a group
    Public Async Function JoinGroup(rkey As String) As Task
        If connection IsNot Nothing Then
            Await connection.InvokeAsync("JoinGroup", rkey)
        End If
    End Function

    ' Send message to group
    Public Async Function SendMessage(rkey As String, message As String) As Task
        If connection IsNot Nothing Then
            Await connection.InvokeAsync("SendMessage", rkey, message)
        End If
    End Function

    ' Events to notify UI
    Public Event MessageReceived(rkey As String, message As String)
    Public Event Connected()
End Class
