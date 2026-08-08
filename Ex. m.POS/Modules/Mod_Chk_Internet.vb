Imports System.Net
Imports Spire.Pdf.HtmlConverter

Module Mod_Chk_Internet
    Public Function IsConnectedToInternet() As Boolean
        Try
            If My.Computer.Network.IsAvailable Then
                Dim IPHost As IPHostEntry
                Try
                    Dim chkIp As String = "www.google.com"
                    If SrvAddress <> "" Then chkIp = SrvAddress
                    Try
                        IPHost = Dns.GetHostEntry(chkIp)
                        Return True
                    Catch ex As Exception
                        IPHost = Dns.GetHostEntry("www.google.com")
                        Return True
                    End Try
                Catch
                    Return False
                End Try
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function IsConnectedToInternet_Splesh() As Boolean
        Try
            If My.Computer.Network.IsAvailable Then
                Dim IPHost As IPHostEntry
                Try
                    Dim chkIp As String = "www.google.com"
                    IPHost = Dns.GetHostEntry(chkIp)
                    Return True
                Catch
                    Return False
                End Try
            Else
                Return False
            End If
        Catch ex As Exception
            Return False
        End Try
    End Function
End Module
