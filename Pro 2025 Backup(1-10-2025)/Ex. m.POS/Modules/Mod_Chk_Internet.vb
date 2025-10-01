Imports System.Net

Module Mod_Chk_Internet
    Public Function IsConnectedToInternet() As Boolean
        'Return True
        If My.Computer.Network.IsAvailable Then
            Try
                Dim chkIp As String = "www.google.com" ' LoginConn.DataSource "150.95.88.102" '
                If SrvAddress <> "" Then chkIp = SrvAddress
                Dim IPHost As IPHostEntry = Dns.GetHostEntry(chkIp) '"www.google.com")

                Return True
            Catch
                Return False
            End Try
        Else
            Return False
        End If
    End Function

End Module
